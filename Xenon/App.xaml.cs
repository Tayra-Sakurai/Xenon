// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using CommunityToolkit.Mvvm.DependencyInjection;
using Krypton.Models;
using Krypton.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using OllamaSharp;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Xenon
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();

            Ioc.Default.ConfigureServices(GetService());
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }

        private static IServiceProvider GetService()
        {
            ServiceCollection services = new();

            services.AddChatClient(new OllamaApiClient(
                new Uri("http://localhost:11434"),
                "gemma4:e2b"));

            services.AddEmbeddingGenerator(
                new OllamaApiClient(
                    new OllamaApiClient.Configuration
                    {
                        Model = "embeddinggemma-2:270m",
                        Uri = new("http://localhost:11434"),
                    }));

            services.AddChromaVectorStore(
                provider => new("http://localhost:8000"),
                provider => new()
                {
                    EmbeddingGenerator = provider.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>(),
                });

            services.AddSingleton<IModelIOService<PersonResumeData>, KryptonModelIOService>();

            return services.BuildServiceProvider();
        }
    }
}
