using System;
using System.ComponentModel;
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
    /// The fixed chrome is laid out in RoleShellForm.Designer.cs; the navigation buttons are built from the role's menu.
    /// </summary>
    [TypeDescriptionProvider(typeof(AbstractControlDescriptionProvider<RoleShellForm, Form>))]   // lets the Designer open this abstract form
    public abstract partial class RoleShellForm : Form, IPageHost
    {
        private readonly User _user;
        private readonly List<Button> _navButtons = new List<Button>();
        private readonly Dictionary<Button, NavItem> _map = new Dictionary<Button, NavItem>();
        private IList<NavItem> _items;

        public bool LoggedOut { get; private set; }

        protected RoleShellForm(User user)
        {
            _user = user;
            InitializeComponent();
            Text = "Nove \u2014 " + user.RoleLabel;
            DoubleBuffered = true;
            pnlHeader.Paint += (s, ev) => { using (var p = new Pen(Theme.Gold, 2)) ev.Graphics.DrawLine(p, 0, 59, pnlHeader.Width, 59); };
            pnlHeader.Resize += (s, ev) => LayoutHeader();
            badgeRole.Text = user.RoleLabel.ToUpperInvariant(); badgeRole.Fill = RoleColor(user.Role); badgeRole.TextColor = Color.White;
            badgeUser.Text = user.FullName; badgeUser.Fill = Theme.HeadingFill; badgeUser.TextColor = Theme.Black;
        }

        protected abstract IList<NavItem> BuildMenu();
        protected virtual bool UseTopNav { get { return false; } }
        protected User ShellUser { get { return _user; } }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _items = BuildMenu();
            BuildNavigation();
            Open(_items[0]);
        }

        /// <summary>Adds one button per menu entry; a customer window moves the navigation from the left side to a top bar.</summary>
        private void BuildNavigation()
        {
            SuspendLayout();
            if (UseTopNav)
            {
                pnlNav.Dock = DockStyle.Top; pnlNav.Height = 34;
                lblLogo.Font = Theme.LogoSmall; lblLogo.SetBounds(10, 2, 112, 30); lblLogo.TextAlign = ContentAlignment.MiddleLeft;
                Controls.SetChildIndex(pnlNav, 1);   // below the header, above the page area
                int x = 130;
                foreach (NavItem it in _items) { pnlNav.Controls.Add(MakeNavButton(it, x, 2, 150, 30)); x += 152; }
            }
            else
            {
                int y = 80;
                foreach (NavItem it in _items) { pnlNav.Controls.Add(MakeNavButton(it, 0, y, 180, 36)); y += 38; }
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
            int w = pnlHeader.ClientSize.Width;
            btnLogout.Left = w - 18 - btnLogout.Width; btnLogout.Top = 16;
            badgeUser.Left = btnLogout.Left - 8 - badgeUser.Width; badgeUser.Top = 18;
            badgeRole.Left = badgeUser.Left - 6 - badgeRole.Width; badgeRole.Top = 18;
            lblTitle.Width = Math.Max(100, badgeRole.Left - 30);
        }

        private void btnLogout_Click(object sender, EventArgs e) { DoLogout(); }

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
                pnlContent.SuspendLayout();
                var old = new Control[pnlContent.Controls.Count];
                pnlContent.Controls.CopyTo(old, 0);
                pnlContent.Controls.Clear();
                foreach (Control c in old) c.Dispose();
                pnlContent.Controls.Add(page);
                pnlContent.ResumeLayout(true);
                lblTitle.Text = page.PageTitle;
                foreach (Button b in _navButtons)
                    b.BackColor = _map[b].Title == highlight ? Theme.BlackSoft : Theme.Black;
                page.OnPageShown();
                lblTitle.Text = page.PageTitle;   // some pages know their title only after loading (e.g. product name)
            });
        }

        public void RefreshHeader()
        {
            badgeUser.Text = _user.FullName; badgeUser.Invalidate();
        }

        private void DoLogout()
        {
            LoggedOut = true;
            SessionContext.Clear();
            Close();
        }
    }
}
