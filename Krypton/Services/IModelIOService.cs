// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Krypton.Services
{
    /// <summary>
    /// Basic interface for model-database I/O.
    /// </summary>
    /// <typeparam name="TModel">The model type for the view model.</typeparam>
    public interface IModelIOService<TModel>
        where TModel : class
    {
        /// <summary>
        /// Add a new record to the database.
        /// </summary>
        /// <param name="model">The data to be inserted.</param>
        /// <returns>The asynchronous task.</returns>
        Task InputDataAsync(TModel model);
    }
}
