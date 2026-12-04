// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Krypton.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Krypton.Contexts
{
    public partial class KryptonContext : DbContext
    {
        public DbSet<AgentChatSession> AgentChatSessions { get; set; }

        public KryptonContext(DbContextOptions<KryptonContext> options)
            : base(options)
        { }
    }
}
