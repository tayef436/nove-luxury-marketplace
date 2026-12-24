using System;
using System.ComponentModel;
using System.Windows.Forms;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Models;
using Nove.Services;

namespace Nove.AbstractClasses
{
    /// <summary>What a page may ask its window to do.</summary>
    public interface IPageHost
    {
        /// <summary>Show another page. highlight = the navigation entry that should look selected.</summary>
        void Open(PageControl page, string highlight);
        void RefreshHeader();
    }

    /// <summary>
    /// ABSTRACTION + INHERITANCE: base of every screen that lives inside a role window.
    /// Pages are loaded fresh every time they are shown (OnPageShown), so data is never stale.
    /// </summary>
    [TypeDescriptionProvider(typeof(AbstractControlDescriptionProvider<PageControl, UserControl>))]   // lets the Designer open pages although this class is abstract
    public class PageControl : UserControl
    {
        /// <summary>Pages inside a sidebar window are designed for 820 x 524 (the content area of a 1000 x 584 window).</summary>
        public PageControl() : this(new System.Drawing.Size(820, 524)) { }

        /// <summary>The design size matters for anchored controls: anchors are measured against it.</summary>
        protected PageControl(System.Drawing.Size designSize)
        {
            Size = designSize;
            Dock = DockStyle.Fill;
            BackColor = Theme.Page;
            Font = Theme.Body;
            DoubleBuffered = true;
        }

        /// <summary>Text shown as the page title in the header bar.</summary>
        public virtual string PageTitle { get { return ""; } }

        /// <summary>Called every time the page becomes visible: (re)load data here.</summary>
        public virtual void OnPageShown() { }

        protected User Me { get { return SessionContext.CurrentUser; } }
        /// <summary>Shop of the logged-in brand owner. Every Admin query is filtered with this id (data isolation).</summary>
        protected int MyShopId
        {
            get
            {
                BrandOwner b = SessionContext.CurrentBrand;
                if (b == null) throw new NoveException("This page is only for brand owners.");
                return b.ShopId;
            }
        }

        protected IPageHost Host { get { return FindForm() as IPageHost; } }

        protected void Run(Action a) { Ui.Guard(a); }
    }
}
