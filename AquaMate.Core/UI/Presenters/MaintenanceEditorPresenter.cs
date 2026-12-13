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
using AquaMate.Core.Types;
using AquaMate.Logging;
using BSLib;

namespace AquaMate.UI
{
    public interface IMaintenanceEditorView : IEditorView<Maintenance>
    {
        ComboBox AquariumCombo { get; }
        DateTimePicker TimestampField { get; }
        ComboBox TypeCombo { get; }
        TextBox ValueField { get; }
        TextBox NoteField { get; }
    }


    public class MaintenanceEditorPresenter : EditorPresenter<IModel, Maintenance, IMaintenanceEditorView>
    {
        private readonly ILogger fLogger = LogManager.GetLogger(ALCore.LOG_FILE, ALCore.LOG_LEVEL, "MaintenanceEditorPresenter");


        public MaintenanceEditorPresenter(IMaintenanceEditorView view) : base(view)
        {
            var maintenanceTypesList = ALData.GetNamesList<MaintenanceType>(ALData.MaintenanceTypes);
            fView.TypeCombo.AddRange(maintenanceTypesList, true);
        }

        public override void UpdateView()
        {
            if (fRecord != null) {
                fView.AquariumCombo.AddRange(fModel.QueryAquariumsList(!fRecord.IsNewRecord));
                fView.AquariumCombo.SetSelectedTag(fRecord.AquariumId);

                if (!ALCore.IsZeroDate(fRecord.Timestamp)) {
                    fView.TimestampField.SetCheckedDate(fRecord.Timestamp);
                }

                fView.TypeCombo.SetSelectedTag(fRecord.Type);
                fView.ValueField.SetDecimalVal(fRecord.Value);
                fView.NoteField.Text = fRecord.Note;
            }
        }

        public override bool ApplyChanges()
        {
            try {
                fRecord.AquariumId = fView.AquariumCombo.GetSelectedTag<int>();
                fRecord.Timestamp = fView.TimestampField.Value;
                fRecord.Type = fView.TypeCombo.GetSelectedTag<MaintenanceType>();
                fRecord.Value = fView.ValueField.GetDecimalVal();
                fRecord.Note = fView.NoteField.Text;

                return true;
            } catch (Exception ex) {
                fLogger.WriteError("ApplyChanges()", ex);
                return false;
            }
        }
    }
}
