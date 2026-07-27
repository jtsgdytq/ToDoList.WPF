using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.WPF.Models;

namespace ToDoList.WPF.ViewModels
{
    public class MainViewModel:BindableBase
    {


        public MainViewModel()
        {
            MenuLists = new ObservableCollection<MenuList>();

            AddMenuLisst();
        }
        /// <summary>
        /// 菜单列表
        /// </summary>
        private ObservableCollection<MenuList> menuLists;

		public ObservableCollection<MenuList> MenuLists
		{
			get { return menuLists; }
			set { menuLists = value; RaisePropertyChanged(); }
        }
		

		public void AddMenuLisst()
		{
			MenuLists.Add(new MenuList() { Icon = "Home", Title = "首页", NameSpace = "ToDoList.WPF.Views.HomeView" });
            MenuLists.Add(new MenuList() { Icon = "Account", Title = "账户", NameSpace = "ToDoList.WPF.Views.AccountView" });

            MenuLists.Add(new MenuList() { Icon = "Cog", Title = "设置", NameSpace = "ToDoList.WPF.Views.SettingView" });


        }





	}
}
