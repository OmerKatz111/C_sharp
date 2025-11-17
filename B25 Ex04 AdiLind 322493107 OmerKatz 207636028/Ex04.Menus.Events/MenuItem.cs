using System;
using System.Collections.Generic;

namespace Ex04.Menus.Events
{
    public delegate void MenuItemSelectedEventHandler();
    public class MenuItem
    {
        private readonly List<MenuItem> m_SubMenuItems;
        public event Action ItemSelected;

        public string Title { get; private set; }

        public bool IsLeaf
        {
            get { return ItemSelected != null; }
        }

        public List<MenuItem> SubMenuItems
        {
            get { return m_SubMenuItems; }
        }

        public MenuItem(string i_Title)
        {
            if (string.IsNullOrWhiteSpace(i_Title))
            {
                throw new ArgumentException("Title cannot be null or empty.", i_Title);
            }

            Title = i_Title;
            m_SubMenuItems = new List<MenuItem>();
        }

        public void AddSubMenuItem(MenuItem i_MenuItem)
        {
            if (IsLeaf)
            {
                throw new InvalidOperationException("Cannot add sub-items to a leaf menu item.");
            }

            m_SubMenuItems.Add(i_MenuItem);
        }

        public void Activate()
        {
            OnItemSelected();
        }

        protected virtual void OnItemSelected()
        {
            ItemSelected?.Invoke();
        }
    }
}