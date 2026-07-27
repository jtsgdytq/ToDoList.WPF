using System.Configuration;
using System.Data;
using System.Windows;
using Prism;
using ToDoList.WPF.Views;

namespace ToDoList.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
       
            protected override Window CreateShell()
            {
                return Container.Resolve<MainView>();
            }

            protected override void RegisterTypes(IContainerRegistry containerRegistry)
            {

            }
        

    }
}
