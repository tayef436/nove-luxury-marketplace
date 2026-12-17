using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;
using Nove.Models;
using Nove.Services;

namespace Nove.AbstractClasses
{
    public class NavItem
    {
        public string Title;
        public Func<PageControl> Create;
        public NavItem(string title, Func<PageControl> create) { Title = title; Create = create; }
    }

    /// <summary>
    /// ABSTRACTION + INHERITANCE + POLYMORPHISM: the window every role uses (header with role badge, name and logout +
    /// navigation + page area). A concrete shell only declares its menu; sidebar or top-bar layout is chosen by UseTopNav.
    /// </summary>
    public abstract class RoleShellForm : Form, IPageHost
    {
        private readonly User _user;
        private readonly Panel _header = new Panel();
        private readonly Panel _nav = new Panel();
        private readonly Panel _content = new Panel();
        private readonly Label _title = new Label();
        private readonly List<Button> _navButtons = new List<Button>();
        private readonly Dictionary<Button, NavItem> _map = new Dictionary<Button, NavItem>();
        private Badge _badge, _pill;
        private NoveButton _logout;
        private IList<NavItem> _items;

        public bool LoggedOut { get; private set; }

        protected RoleShellForm(User user)
        {
            _user = user;
            Text = "Nove \u2014 " + user.RoleLabel;
            ClientSize = new Size(1000, 584);
            MinimumSize = new Size(1016, 623);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Page;
            Font = Theme.Body;
            DoubleBuffered = true;
        }

        protected abstract IList<NavItem> BuildMenu();
        protected virtual bool UseTopNav { get { return false; } }
        protected User ShellUser { get { return _user; } }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _items = BuildMenu();
            BuildChrome();
            Open(_items[0]);
        }

        private void BuildChrome()
        {
            SuspendLayout();
            _content.Dock = DockStyle.Fill; _content.BackColor = Theme.Page;
            Controls.Add(_content);

            _header.Dock = DockStyle.Top; _header.Height = 60; _header.BackColor = Color.White;
            _header.Paint += (s, ev) => { using (var p = new Pen(Theme.Gold, 2)) ev.Graphics.DrawLine(p, 0, 59, _header.Width, 59); };
            _title.Font = Theme.Title; _title.ForeColor = Theme.Black; _title.AutoSize = false; _title.Left = 20; _title.Top = 14; _title.Height = 32;
            _header.Controls.Add(_title);

            _badge = new Badge(_user.RoleLabel.ToUpperInvariant(), RoleColor(_user.Role), Color.White) { Width = 98 };
            _pill = new Badge(_user.FullName, Theme.HeadingFill, Theme.Black) { Width = 160 };
            _logout = new NoveButton { Text = "Logout", Style = ButtonStyle.Black, Width = 90, Height = 28 };
            _logout.Click += (s, ev) => DoLogout();
            _header.Controls.Add(_badge); _header.Controls.Add(_pill); _header.Controls.Add(_logout);
            _header.Resize += (s, ev) => LayoutHeader();

            if (UseTopNav)
            {
                _nav.Dock = DockStyle.Top; _nav.Height = 34; _nav.BackColor = Theme.Black;
                var logo = new Label { Text = "Nove", Font = Theme.LogoSmall, ForeColor = Theme.Gold, Left = 10, Top = 2, Width = 112, Height = 30, TextAlign = ContentAlignment.MiddleLeft };
                _nav.Controls.Add(logo);
                int x = 130;
                foreach (NavItem it in _items) { _nav.Controls.Add(MakeNavButton(it, x, 2, 150, 30)); x += 152; }
                Controls.Add(_nav);
                Controls.Add(_header);
            }
            else
            {
                _nav.Dock = DockStyle.Left; _nav.Width = 180; _nav.BackColor = Theme.Black;
                var logo = new Label { Text = "Nove", Font = Theme.Logo, ForeColor = Theme.Gold, Left = 0, Top = 0, Width = 180, Height = 80, TextAlign = ContentAlignment.MiddleCenter };
                _nav.Controls.Add(logo);
                int y = 80;
                foreach (NavItem it in _items) { _nav.Controls.Add(MakeNavButton(it, 0, y, 180, 36)); y += 38; }
                Controls.Add(_header);
                Controls.Add(_nav);
            }
            ResumeLayout(true);
            LayoutHeader();
        }

        private Button MakeNavButton(NavItem it, int x, int y, int w, int h)
        {
            var b = new Button
            {
                Text = it.Title, Left = x, Top = y, Width = w, Height = h, FlatStyle = FlatStyle.Flat, Font = Theme.Body,
                ForeColor = Color.White, BackColor = Theme.Black, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(UseTopNav ? 10 : 18, 0, 0, 0),
                Cursor = Cursors.Hand, UseVisualStyleBackColor = false
            };
            if (UseTopNav) b.TextAlign = ContentAlignment.MiddleCenter;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Theme.BlackSoft;
            b.FlatAppearance.MouseDownBackColor = Theme.BlackSoft;
            b.Click += (s, ev) => Open(_map[(Button)s]);
            _navButtons.Add(b); _map[b] = it;
            return b;
        }

        private void LayoutHeader()
        {
            if (_logout == null) return;
            int w = _header.ClientSize.Width;
            _logout.Left = w - 18 - _logout.Width; _logout.Top = 16;
            _pill.Left = _logout.Left - 8 - _pill.Width; _pill.Top = 18;
            _badge.Left = _pill.Left - 6 - _badge.Width; _badge.Top = 18;
            _title.Width = Math.Max(100, _badge.Left - 30);
        }

        public static Color RoleColor(UserRole role)
        {
            switch (role)
            {
                case UserRole.SuperAdmin: return Theme.Red;
                case UserRole.Admin: return Theme.Amber;
                default: return Theme.Green;
            }
        }

        private void Open(NavItem item)
        {
            Open(item.Create(), item.Title);
        }

        public void Open(PageControl page, string highlight)
        {
            Ui.Guard(delegate
            {
                _content.SuspendLayout();
                var old = new Control[_content.Controls.Count];
                _content.Controls.CopyTo(old, 0);
                _content.Controls.Clear();
                foreach (Control c in old) c.Dispose();
                _content.Controls.Add(page);
                _content.ResumeLayout(true);
                _title.Text = page.PageTitle;
                foreach (Button b in _navButtons)
                    b.BackColor = _map[b].Title == highlight ? Theme.BlackSoft : Theme.Black;
                page.OnPageShown();
                _title.Text = page.PageTitle;   // some pages know their title only after loading (e.g. product name)
            });
        }

        public void RefreshHeader()
        {
            _pill.Text = _user.FullName; _pill.Invalidate();
        }

        private void DoLogout()
        {
            LoggedOut = true;
            SessionContext.Clear();
            Close();
        }
    }
}
