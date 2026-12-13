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
    public interface ISpeciesEditorView : IEditorView<Species>
    {
        TextBox NameField { get; }
        TextBox DescriptionField { get; }
        ComboBox TypeCombo { get; }
        TextBox ScientificNameField { get; }
        ComboBox BioFamilyCombo { get; }
        TextBox TempMinField { get; }
        TextBox TempMaxField { get; }
        TextBox PHMinField { get; }
        TextBox PHMaxField { get; }
        TextBox GHMinField { get; }
        TextBox GHMaxField { get; }
        TextBox AdultSizeField { get; }
        TextBox LifeSpanField { get; }
        ComboBox SwimLevelCombo { get; }
        ComboBox DistributionCombo { get; }
        ComboBox HabitatCombo { get; }
        ComboBox CareLevelCombo { get; }
        ComboBox TemperamentCombo { get; }
    }


    public class SpeciesEditorPresenter : EditorPresenter<IModel, Species, ISpeciesEditorView>
    {
        private readonly ILogger fLogger = LogManager.GetLogger(ALCore.LOG_FILE, ALCore.LOG_LEVEL, "SpeciesEditorPresenter");


        public SpeciesEditorPresenter(ISpeciesEditorView view) : base(view)
        {
            var speciesTypesList = ALData.GetNamesList<SpeciesType>(ALData.SpeciesTypes);
            fView.TypeCombo.AddRange(speciesTypesList, true);

            var swimLevelsList = ALData.GetNamesList<SwimLevel>(ALData.SwimLevels);
            fView.SwimLevelCombo.AddRange(swimLevelsList, false);

            var careLevelsList = ALData.GetNamesList<CareLevel>(ALData.CareLevels);
            fView.CareLevelCombo.AddRange(careLevelsList, false);

            var temperamentsList = ALData.GetNamesList<Temperament>(ALData.Temperaments);
            fView.TemperamentCombo.AddRange(temperamentsList, false);
        }

        public override void UpdateView()
        {
            fView.NameField.Text = fRecord.Name;
            fView.DescriptionField.Text = fRecord.Description;
            fView.TypeCombo.SetSelectedTag(fRecord.Type);
            fView.ScientificNameField.Text = fRecord.ScientificName;

            fView.BioFamilyCombo.AddRange(fModel.QuerySpeciesFamilies(), true);
            fView.BioFamilyCombo.Text = fRecord.BioFamily;
            fView.CareLevelCombo.SetSelectedTag(fRecord.CareLevel);

            fView.TempMinField.SetDecimalVal(fRecord.TempMin);
            fView.TempMaxField.SetDecimalVal(fRecord.TempMax);
            fView.PHMinField.SetDecimalVal(fRecord.PHMin);
            fView.PHMaxField.SetDecimalVal(fRecord.PHMax);
            fView.GHMinField.SetDecimalVal(fRecord.GHMin);
            fView.GHMaxField.SetDecimalVal(fRecord.GHMax);

            if (fRecord.Type == SpeciesType.Fish) {
                fView.AdultSizeField.SetDecimalVal(fRecord.AdultSize);
                fView.LifeSpanField.SetDecimalVal(fRecord.LifeSpan);
                fView.SwimLevelCombo.SetSelectedTag(fRecord.SwimLevel);
                fView.TemperamentCombo.SetSelectedTag(fRecord.Temperament);
            }

            fView.DistributionCombo.AddRange(fModel.QuerySpeciesDistributions(), true);
            fView.DistributionCombo.Text = fRecord.Distribution;

            fView.HabitatCombo.AddRange(fModel.QuerySpeciesHabitats(), true);
            fView.HabitatCombo.Text = fRecord.Habitat;
        }

        public override bool ApplyChanges()
        {
            try {
                fRecord.Name = fView.NameField.Text;
                fRecord.Description = fView.DescriptionField.Text;
                fRecord.Type = fView.TypeCombo.GetSelectedTag<SpeciesType>();
                fRecord.ScientificName = fView.ScientificNameField.Text;
                fRecord.BioFamily = fView.BioFamilyCombo.Text;
                fRecord.CareLevel = fView.CareLevelCombo.GetSelectedTag<CareLevel>();

                fRecord.TempMin = (float)fView.TempMinField.GetDecimalVal();
                fRecord.TempMax = (float)fView.TempMaxField.GetDecimalVal();
                fRecord.PHMin = (float)fView.PHMinField.GetDecimalVal();
                fRecord.PHMax = (float)fView.PHMaxField.GetDecimalVal();
                fRecord.GHMin = (float)fView.GHMinField.GetDecimalVal();
                fRecord.GHMax = (float)fView.GHMaxField.GetDecimalVal();

                if (ALCore.IsAnimal(fRecord.Type)) {
                    fRecord.AdultSize = (float)fView.AdultSizeField.GetDecimalVal();
                    fRecord.LifeSpan = (float)fView.LifeSpanField.GetDecimalVal();
                    fRecord.SwimLevel = fView.SwimLevelCombo.GetSelectedTag<SwimLevel>();
                    fRecord.Temperament = fView.TemperamentCombo.GetSelectedTag<Temperament>();
                }

                fRecord.Distribution = fView.DistributionCombo.Text;
                fRecord.Habitat = fView.HabitatCombo.Text;

                return true;
            } catch (Exception ex) {
                fLogger.WriteError("ApplyChanges()", ex);
                return false;
            }
        }

        public void ChangeSelectedType()
        {
            SpeciesType type = fView.TypeCombo.GetSelectedTag<SpeciesType>();

            bool isFish = (type == SpeciesType.Fish);
            bool isInvertebrate = (type == SpeciesType.Invertebrate);

            fView.AdultSizeField.Enabled = isFish || isInvertebrate;
            fView.LifeSpanField.Enabled = isFish || isInvertebrate;
            fView.SwimLevelCombo.Enabled = isFish || isInvertebrate;
            fView.TemperamentCombo.Enabled = isFish || isInvertebrate;

            switch (type) {
                case SpeciesType.Fish:
                    break;

                case SpeciesType.Invertebrate:
                    break;

                case SpeciesType.Plant:
                    break;

                case SpeciesType.Coral:
                    break;
            }
        }
    }
}
