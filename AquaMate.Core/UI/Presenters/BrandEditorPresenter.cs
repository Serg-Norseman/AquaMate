/*
 *  AquaMate, home aquariums manager.
 *  Copyright (C) 2019-2026 by Sergey V. Zhdanovskih.
 *  
 *  Licensed under the GNU General Public License (GPL) v3.
 *  See LICENSE file in the project root for full license information.
 */

using System;
using System.Windows.Forms;
using AquaMate.Core;
using AquaMate.Core.Model;
using AquaMate.Logging;
using BSLib;

namespace AquaMate.UI
{
    public interface IBrandEditorView : IEditorView<Brand>
    {
        TextBox NameField { get; }
        ComboBox CountryCombo { get; }
        TextBox WebSiteField { get; }
        TextBox EmailField { get; }
        TextBox NoteField { get; }
    }


    public class BrandEditorPresenter : EditorPresenter<IModel, Brand, IBrandEditorView>
    {
        private readonly ILogger fLogger = LogManager.GetLogger<BrandEditorPresenter>();


        public BrandEditorPresenter(IBrandEditorView view) : base(view)
        {
        }

        public override void UpdateView()
        {
            if (fRecord != null) {
                fView.NameField.Text = fRecord.Name;

                fView.CountryCombo.AddRange(fModel.QueryBrandCountries(), true);
                fView.CountryCombo.Text = fRecord.Country;

                fView.WebSiteField.Text = fRecord.WebSite;
                fView.EmailField.Text = fRecord.Email;
                fView.NoteField.Text = fRecord.Note;
            }
        }

        public override bool ApplyChanges()
        {
            try {
                fRecord.Name = fView.NameField.Text;
                fRecord.Country = fView.CountryCombo.Text;
                fRecord.WebSite = fView.WebSiteField.Text;
                fRecord.Email = fView.EmailField.Text;
                fRecord.Note = fView.NoteField.Text;

                return true;
            } catch (Exception ex) {
                fLogger.WriteError("ApplyChanges()", ex);
                return false;
            }
        }
    }
}
