// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Krypton.Models;
using Microsoft.Extensions.VectorData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Krypton.Services
{
    public class KryptonModelIOService : IModelIOService<PersonResumeData>
    {
        private readonly VectorStoreCollection<int, PersonData> collection;

        public KryptonModelIOService(VectorStore vectorStore)
        {
            collection = vectorStore.GetCollection<int, PersonData>("person");
        }

        public async Task InitializeAsync()
        {
            await collection.EnsureCollectionExistsAsync();
        }

        public async Task InputDataAsync(PersonResumeData model)
        {
            PersonData data = new()
            {
                Content = model.Name,
                Name = "氏名",
            };
            await collection.UpsertAsync(data);

            await collection.UpsertAsync(new PersonData
            {
                Content = model.Notes,
                Name = "自己PR、志望動機など",
            });

            await collection.UpsertAsync(new PersonData
            {
                Content = model.Hopes,
                Name = "希望欄",
            });

            foreach (
                HistoryDetail historyDetail in model.History)
                await collection.UpsertAsync(new PersonData
                {
                    Content = historyDetail.Notes,
                    Name = historyDetail.Title,
                });
        }
    }
}
