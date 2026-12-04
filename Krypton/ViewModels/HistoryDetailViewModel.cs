// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Krypton.Messages;
using Krypton.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Krypton.ViewModels
{
    [ObservableRecipient]
    public partial class HistoryDetailViewModel : ObservableValidator, IRecipient<HistoryDetailProvidedMessage>
    {
        [ObservableProperty]
        public partial ObservableCollection<HistoryDetail> HistoryDetails { get; set; }

        private HistoryDetail historyDetail;

        public int HistoryIndex
        {
            get;
            set
            {
                if (SetProperty(ref field, value, false))
                {
                    historyDetail = value == -1 ? new() : HistoryDetails[value];
                    OnPropertyChanged(nameof(Title));
                    OnPropertyChanged(nameof(Notes));
                }
            }
        } = -1;

        public HistoryDetailViewModel()
        {
            Messenger = WeakReferenceMessenger.Default;
            HistoryDetails = [];
            historyDetail = new();
        }

        private void LoadList(IList<HistoryDetail> historyDetails)
        {
            HistoryDetails.Clear();

            foreach (HistoryDetail historyDetail in historyDetails)
                HistoryDetails.Add(historyDetail);

            HistoryIndex = -1;
        }

        public void Receive(HistoryDetailProvidedMessage message)
        {
            LoadList(message.Value);
        }

        [Required]
        public string Title
        {
            get => historyDetail.Title;
            set => SetProperty(historyDetail.Title, value, historyDetail, (m, v) => m.Title = v, true);
        }

        [Required]
        public string Notes
        {
            get => historyDetail.Notes;
            set => SetProperty(historyDetail.Notes, value, historyDetail, (m, v) => m.Notes = v, true);
        }

        [RelayCommand(CanExecute = nameof(CanApplyChanges))]
        private void ApplyChanges()
        {
            if (HasErrors)
                return;

            if (HistoryIndex == -1)
                HistoryDetails.Add(historyDetail);
            else
                HistoryDetails[HistoryIndex] = historyDetail;

            WeakReferenceMessenger.Default.Send(new HistoryDetailUpdatedMessage(HistoryDetails));
        }

        private bool CanApplyChanges()
        {
            return !HasErrors;
        }
    }
}
