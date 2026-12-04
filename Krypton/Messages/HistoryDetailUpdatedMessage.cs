// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using CommunityToolkit.Mvvm.Messaging.Messages;
using Krypton.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Krypton.Messages
{
    public class HistoryDetailUpdatedMessage : ValueChangedMessage<IList<HistoryDetail>>
    {
        public HistoryDetailUpdatedMessage(IList<HistoryDetail> value)
            : base(value) { }
    }
}
