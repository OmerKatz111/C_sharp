using System;
using System.Collections.Generic;

namespace Ex04.Menus.Interfaces
{
    public class MenuItem
    {
        private readonly List<MenuItem> m_SubMenuItems;
        private readonly IMenuAction m_Action;
        public string Title { get; private set; }

        public bool IsLeaf
        {
            get { return m_Action != null; }
        }

        public List<MenuItem> SubMenuItems
        {
            get { return m_SubMenuItems; }
        }
        public MenuItem(string i_Title, IMenuAction i_Action = null)
        {
            if (string.IsNullOrWhiteSpace(i_Title))
            {
                throw new ArgumentException("The title should not be null or empty.", i_Title);
            }

            Title = i_Title;
            m_Action = i_Action;
            m_SubMenuItems = new List<MenuItem>();
        }

        public void AddSubMenuItem(MenuItem i_MenuItem)
        {
            if (IsLeaf)
            {
                throw new Exception("Cannot add sub-items to a leaf.");
            }

            m_SubMenuItems.Add(i_MenuItem);
        }

        public void Activate()
        {
            if (m_Action != null)
            {
                m_Action.Execute();
            }
        }
    }
}