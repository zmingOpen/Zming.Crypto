using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace Zming.Crypto.ViewModel
{
    public class ViewModelLocator
    {
        public ViewModelLocator()
        {
            Ioc.Default.ConfigureServices(
                new ServiceCollection()
                    .AddTransient<MainWindowViewModel>()
                    .BuildServiceProvider()
            );
        }

        public MainWindowViewModel MainWindow => Ioc.Default.GetRequiredService<MainWindowViewModel>();
    }
}
