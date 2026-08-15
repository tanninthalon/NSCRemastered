using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NSC.Interaction;
using NSC.Inventory;
using NSC.OrganInvestigation;
using NSC.Quest;
using NSC.Room;
using NSC.Tools;
using NSC.UI.Report;
using UnityEditor;
using UnityEngine;

namespace NSC.Editor
{
    public static class CaseInteractionInstaller
    {
        private const string GeneratedRoot = "_CaseQuestInteractions";
        private const string PlaceholderDirectory = "Assets/Organs";
        private static readonly FieldInfo BehaviorsField = typeof(ToolInteractable).GetField("_behaviors", BindingFlags.Instance | BindingFlags.NonPublic);

        [MenuItem("NSC/Case Content/Install Glass Half Empty Interactions")]
        public static void Install()
        {
            try
            {
                UpdateCaseClues();
                ConfigureQuestRequirements();
                BuildOrganAccessPlaceholder();
                BuildOrganHubPlaceholder();
                BuildHistologyProcessorPlaceholder();
                InstallForensicInteractions();
                InstallXrayInteractions();
                InstallLabInteractions();
                InstallMicroscopeInteractions();
                InstallSpectrometerInteractions();
                InstallOrganSpecimenInteractions();
                InstallReportQuestBridge();
            }
            finally
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            Debug.Log("[CaseInteractionInstaller] Glass Half Empty quest interactions installed successfully.");
        }

        private static void UpdateCaseClues()
        {
            ClueData temperature = Load<ClueData>("Assets/CluesData/Temperature.asset");
            if (temperature != null && temperature.Updates.Count > 0)
            {
                temperature.Updates[0].StringValue = "July 10, 2026, approximately 7:30 P.M. - 9:30 P.M.";
                EditorUtility.SetDirty(temperature);
            }

            ClueData facial = Load<ClueData>("Assets/CluesData/HeadLacerationMeasured.asset");
            if (facial != null && !facial.Updates.Any(update => update.StringValue.Contains("ecchymosis", StringComparison.OrdinalIgnoreCase)))
            {
                facial.Updates.Add(new ClueFieldUpdate
                {
                    FieldToUpdate = ReportField.MarkAndWound,
                    BodyPartValue = NSC.UI.Report.BodyPart.Head,
                    StringValue = "Left facial ecchymosis, 4.8 x 3.5 cm, with deep soft-tissue hemorrhage."
                });
                EditorUtility.SetDirty(facial);
            }

            const string abrasionPath = "Assets/CluesData/RightHandAbrasion.asset";
            ClueData abrasion = Load<ClueData>(abrasionPath);
            if (abrasion == null)
            {
                abrasion = ScriptableObject.CreateInstance<ClueData>();
                abrasion.ClueID = "right_hand_abrasion";
                abrasion.Updates.Add(new ClueFieldUpdate
                {
                    FieldToUpdate = ReportField.MarkAndWound,
                    BodyPartValue = NSC.UI.Report.BodyPart.RightHand,
                    StringValue = "Superficial abrasion on the dorsum of the right hand, 0.5 x 0.3 cm."
                });
                AssetDatabase.CreateAsset(abrasion, abrasionPath);
            }
        }

        private static void ConfigureQuestRequirements()
        {
            SetQuestClues("Assets/Quests/Postmortem/MeasureTemperature.asset", "temperature");
            SetQuestClues("Assets/Quests/Postmortem/GastricContent.asset", "stomach_internal_examination", "toxicology_vitreous");
            SetQuestClues("Assets/Quests/Injuries/FacialLaceration.asset", "laceration_head");
            SetQuestClues("Assets/Quests/Injuries/Ecchymosis.asset", "laceration_head");
            SetQuestClues("Assets/Quests/Injuries/ForearmContusion.asset", "contuision");
            SetQuestClues("Assets/Quests/Injuries/HandAbration.asset", "right_hand_abrasion");
            SetQuestClues("Assets/Quests/Evidence/ReviewFingernail.asset", "trace_fingernail_trace");
            SetQuestClues("Assets/Quests/Evidence/ReviewBuccal.asset", "trace_hair_standard", "trace_buccal_reference");
            SetQuestClues("Assets/Quests/Cranium/BrainExam.asset", "brain_internal_examination");
            SetQuestClues("Assets/Quests/Thorax/CoronaExam.asset", "heart_internal_examination");
            SetQuestClues("Assets/Quests/Thorax/PneumonicExam.asset", "lungs_internal_examination");
            SetQuestClues("Assets/Quests/Thorax/HepaticExam.asset", "liver_internal_examination", "gallbladder_internal_examination");
            SetQuestClues("Assets/Quests/Thorax/PyloricExam.asset", "stomach_internal_examination");
            SetQuestClues("Assets/Quests/Thorax/PancreaticExam.asset", "pancreas_internal_examination", "spleen_internal_examination");
            SetQuestClues("Assets/Quests/Thorax/IntestineExam.asset", "esophagus_internal_examination", "intestines_internal_examination");
            SetQuestClues("Assets/Quests/Thorax/RenalExam.asset", "kidneys_internal_examination", "urinary_bladder_internal_examination");
            SetQuestClues("Assets/Quests/Histology/ReviewSlides.asset",
                "brain_histology_examination", "heart_histology_examination", "lung_histology_examination",
                "liver_histology_examination", "kidneys_histology_examination", "pancreas_histology_examination",
                "adrenal_glands_histology_examination", "thyroid_histology_examination",
                "facial_wound_histology_examination", "forearm_contusion_histology_examination");
            SetQuestClues("Assets/Quests/ToxTest/PeripheralBlood.asset", "glass_half_empty_peripheral_blood_toxicology");
            SetQuestClues("Assets/Quests/ToxTest/GastricContent.asset", "toxicology_gastric_contents");
            SetQuestClues("Assets/Quests/ToxTest/UrineTest.asset", "toxicology_urine");
            SetQuestClues("Assets/Quests/ToxTest/LiverTest.asset", "toxicology_liver_tissue");
            SetQuestClues("Assets/Quests/ToxTest/HeartBloodTest.asset", "toxicology_heart_blood");
            SetQuestClues("Assets/Quests/ToxTest/KidneyTest.asset", "toxicology_kidney_tissue");
            SetQuestClues("Assets/Quests/ToxTest/BileTest.asset", "toxicology_bile");
            SetQuestClues("Assets/Quests/ToxTest/VitreousTest.asset", "toxicology_vitreous");
        }

        private static void SetQuestClues(string path, params string[] clueIds)
        {
            QuestSO quest = Load<QuestSO>(path);
            if (quest == null)
                return;

            quest.AutoCompleteFromClues = true;
            quest.RequiredClueIDs = clueIds.ToList();
            EditorUtility.SetDirty(quest);
        }

        private static void InstallForensicInteractions()
        {
            EditPrefab("Assets/Rooms/ForensicRoom.prefab", root =>
            {
                RemoveGenerated(root);
                Transform generated = NewRoot(root.transform);

                AddBodyFinding(generated, "AppendectomyScar", new Vector3(1.15f, -1.1f), "appendix_scar_examination", "Healed right lower abdominal appendectomy scar, 3.0 x 0.2 cm.", ToolType.Pen);
                AddBodyFinding(generated, "ShoulderNevus", new Vector3(-1.35f, 1.25f), "shoulder_nevus", "Brown nevus on the posterior left shoulder, 0.6 cm.", ToolType.Pen);
                AddBodyFinding(generated, "VaccinationScar", new Vector3(-1.65f, 0.8f), "shoulder_scar_examination", "Healed vaccination scar over the left deltoid, 0.8 cm.", ToolType.Pen);
                AddBodyFinding(generated, "OralFroth", new Vector3(0.2f, 2.55f), "frothing", "Dried clear-white froth is present at the right corner of the mouth; no corrosive burn is seen.", ToolType.Pen);
                AddBodyFinding(generated, "LipDiscoloration", new Vector3(-0.2f, 2.35f), "lip_discoloration", "The lips and nail beds show dusky discoloration.", ToolType.Pen);
                AddPairedFinding(generated, "LigatureSurvey", "ligature_mark", "No ligature mark is present.", ToolType.Pen,
                    new Vector3(-0.28f, 2.0f), new Vector3(0.28f, 2.0f));
                AddPairedFinding(generated, "InjectionSurvey", "arm_injection", "No recent injection or needle track is identified.", ToolType.Pen,
                    new Vector3(-2.05f, 0.7f), new Vector3(2.05f, 0.7f));
                AddPairedFinding(generated, "ChemicalBurnSurvey", "chemical_burn", "No chemical burns are identified on the skin or oral mucosa.", ToolType.Pen,
                    new Vector3(-0.7f, 0.2f), new Vector3(0.7f, 0.2f));
                AddBodyFinding(generated, "ScalpHemorrhage", new Vector3(-0.45f, 2.75f), "scalp_hemnorrhage", "Reflection of the scalp reveals focal left facial/scalp hemorrhage.", ToolType.Scalpel);
                AddBodyFinding(generated, "SkullSurvey", new Vector3(0.45f, 2.75f), "skull_examination", "The skull is intact without fracture.", ToolType.Forceps);
                AddBodyFinding(generated, "DuraSurvey", new Vector3(0f, 2.95f), "dura_examination", "The dura is intact with no traumatic intracranial hemorrhage.", ToolType.Forceps);
                AddBodyFinding(generated, "OralNeckSurvey", new Vector3(0f, 1.75f), "oral_examination", "No oral corrosive injury, hyoid fracture, neck muscle hemorrhage, or airway obstruction is identified.", ToolType.Pen);
                AddBodyFinding(generated, "FatAndMuscle", new Vector3(-0.65f, -0.2f), "fat_muscle", "Subcutaneous abdominal fat measures 2.2 cm; skeletal muscle is normally developed.", ToolType.Ruler);
                AddBodyFinding(generated, "PleuralFluid", new Vector3(-0.65f, 0.55f), "pleural_fluid", "Pleural cavities contain 10 mL right and 8 mL left of clear fluid.", ToolType.Syringe);
                AddBodyFinding(generated, "PericardialFluid", new Vector3(0f, 0.55f), "precardial_fluid", "Pericardial sac contains 18 mL of clear fluid.", ToolType.Syringe);
                AddBodyFinding(generated, "PeritonealFluid", new Vector3(0.65f, -0.25f), "peritoneal_fluid", "Peritoneal cavity contains 20 mL of clear fluid.", ToolType.Syringe);

                AddCollection(generated, "HairStandardCollection", new Vector3(-0.45f, 3.15f), ToolType.Forceps,
                    Load<ItemSO>("Assets/Items/HairStandard.asset"), "hair_collect", "Hair standard collected.", "case_hair_standard");
                AddCollection(generated, "BuccalSwabCollection", new Vector3(0.45f, 2.2f), ToolType.Swab,
                    Load<ItemSO>("Assets/Items/BuccalSwab.asset"), "buccal_swab", "Buccal reference swab collected.", "case_buccal_swab");
                AddCollection(generated, "VitreousCollection", new Vector3(0.35f, 2.8f), ToolType.Syringe,
                    Load<ItemSO>("Assets/Items/VitreousHumor.asset"), "vitreous_humor", "Vitreous humor collected.", "case_vitreous");
                AddPairedCollection(generated, "FingernailScraping", new Vector3(-2.65f, -0.1f), new Vector3(2.65f, -0.1f), ToolType.Forceps,
                    Load<ItemSO>("Assets/Items/FingernailScrapings.asset"), "finger_scraping", "Fingernail scrapings collected.", "case_fingernails");

                ClueData abrasion = Load<ClueData>("Assets/CluesData/RightHandAbrasion.asset");
                AddHitbox(generated, "RightHandAbrasion", new Vector3(2.65f, -0.25f), new Vector2(0.35f, 0.35f), Finding(ToolType.Pen, "", "Right-hand abrasion documented.", abrasion));

                ConfigureExistingWound(root, "Head", "Laceration", Load<ClueData>("Assets/CluesData/HeadLacerationUnmeasured.asset"),
                    Load<ClueData>("Assets/CluesData/HeadLacerationMeasured.asset"), Load<ItemSO>("Assets/Items/FacialWoundTissue.asset"), "facial_wound_sample");
                ConfigureExistingWound(root, "LForearm", "Contuision", Load<ClueData>("Assets/CluesData/ContuisionUnmeasured.asset"),
                    Load<ClueData>("Assets/CluesData/ContuisionMeasured.asset"), Load<ItemSO>("Assets/Items/ForearmContusionTissue.asset"), "forearm_wound_sample");
                ConfigurePeripheralBlood(root);
                ConfigureOpenBodyQuest(root);

                GameObject organAccess = Load<GameObject>($"{PlaceholderDirectory}/AdditionalOrganAccessPlaceholder.prefab");
                Transform torsoOpened = Find(root.transform, "TorsoOpened");
                if (organAccess != null && torsoOpened != null)
                    PrefabUtility.InstantiatePrefab(organAccess, torsoOpened);
            });
        }

        private static void ConfigureExistingWound(GameObject root, string parentName, string woundName, ClueData previewClue, ClueData measuredClue, ItemSO tissue, string sampleKey)
        {
            Transform parent = Find(root.transform, parentName);
            Transform wound = parent != null ? Find(parent, woundName) : null;
            ToolInteractable interactable = wound != null ? wound.GetComponent<ToolInteractable>() : null;
            if (interactable == null)
                return;

            List<ToolBehaviorEntry> behaviors = GetBehaviors(interactable);
            foreach (ToolBehaviorEntry behavior in behaviors.Where(entry => entry.RequiredTool == ToolType.Pen && entry.ClueToCollect == previewClue))
            {
                behavior.Actions &= ~BehaviorType.UpdateReport;
                behavior.Actions |= BehaviorType.ShowTextPopup;
                behavior.TextPopupBody = "Visible injury identified. Measure it before committing the finding to the report.";
            }

            foreach (ToolBehaviorEntry behavior in behaviors.Where(entry => entry.RequiredTool == ToolType.Ruler))
                behavior.ClueToCollect = measuredClue;

            AddUniqueBehavior(behaviors, new ToolBehaviorEntry
            {
                RequiredTool = ToolType.Scalpel,
                Actions = BehaviorType.GiveItem | BehaviorType.ShowTextPopup |
                    (parentName == "Head" ? BehaviorType.CompleteQuest : (BehaviorType)0),
                ItemToGive = tissue,
                QuestIDToComplete = parentName == "Head" ? "hemorrhage" : "",
                TextPopupBody = $"{tissue.DisplayName} collected for histology.",
                OneShot = true,
                OneShotSharedKey = sampleKey
            });
            SetBehaviors(interactable, behaviors);
            wound.gameObject.SetActive(true);
        }

        private static void ConfigurePeripheralBlood(GameObject root)
        {
            ItemSO blood = Load<ItemSO>("Assets/Items/CasePeripheralFemoralBlood.asset");
            foreach (Transform transform in root.GetComponentsInChildren<Transform>(true).Where(item => item.name == "BloodDraw"))
            {
                ToolInteractable interactable = transform.GetComponent<ToolInteractable>();
                if (interactable == null)
                    continue;

                SetBehaviors(interactable, new List<ToolBehaviorEntry>
                {
                    Collection(ToolType.Syringe, blood, "peripheral_femoral_blood", "Peripheral femoral blood collected.", "case_peripheral_blood")
                });
                transform.gameObject.SetActive(true);
            }
        }

        private static void ConfigureOpenBodyQuest(GameObject root)
        {
            Transform opened = Find(root.transform, "TorsoIncised");
            ToolInteractable interactable = opened != null ? opened.GetComponent<ToolInteractable>() : null;
            if (interactable == null)
                return;

            List<ToolBehaviorEntry> behaviors = GetBehaviors(interactable);
            foreach (ToolBehaviorEntry behavior in behaviors)
            {
                behavior.Actions |= BehaviorType.CompleteQuest;
                behavior.QuestIDToComplete = "open_body";
            }
            SetBehaviors(interactable, behaviors);
        }

        private static void InstallXrayInteractions()
        {
            EditPrefab("Assets/Rooms/XrayRoom.prefab", root =>
            {
                RemoveGenerated(root);
                Transform generated = NewRoot(root.transform);
                AddBodyFinding(generated, "HeadImaging", new Vector3(0f, 2.6f), "head_imaging", "Head imaging: no skull fracture or radiopaque foreign body; mild facial soft-tissue swelling.", ToolType.Pen);
                AddBodyFinding(generated, "NeckImaging", new Vector3(0f, 1.85f), "neck_imaging", "Neck imaging: no hyoid or laryngeal framework fracture.", ToolType.Pen);
                AddBodyFinding(generated, "ChestImaging", new Vector3(0f, 0.75f), "chest_imaging", "Chest imaging: no rib fracture or pneumothorax.", ToolType.Pen);
                AddBodyFinding(generated, "AbdomenImaging", new Vector3(0f, -0.55f), "abdomen_imaging", "Abdomen and pelvis imaging: no acute skeletal injury.", ToolType.Pen);
            });
        }

        private static void InstallLabInteractions()
        {
            EditPrefab("Assets/Rooms/LabRoom.prefab", root =>
            {
                Transform analyzer = Find(root.transform, "TraceEvidenceAnalyzer (1)");
                ToolInteractable interactable = analyzer != null ? analyzer.GetComponent<ToolInteractable>() : null;
                if (interactable == null)
                    return;

                List<ToolBehaviorEntry> behaviors = GetBehaviors(interactable);
                foreach (ToolBehaviorEntry behavior in behaviors.Where(entry => entry.RequiredTool == ToolType.CustomItem && entry.RequiredItem != null))
                {
                    behavior.ConsumeRequiredItemOnUse = true;
                    behavior.Actions |= BehaviorType.ShowTextPopup;
                    behavior.TextPopupBody = $"{behavior.RequiredItem.DisplayName} analyzed; result added to the report.";
                    behavior.OneShot = true;
                    behavior.OneShotSharedKey = $"trace_analysis_{behavior.RequiredItem.ItemID}";
                }
                SetBehaviors(interactable, behaviors);
            });
        }

        private static void InstallMicroscopeInteractions()
        {
            EditPrefab("Assets/Rooms/MicroscopeRoom.prefab", root =>
            {
                RemoveGenerated(root);
                Transform generated = NewRoot(root.transform);
                ToolInteractable microscope = AddHitbox(generated, "CaseSlideReview", Vector3.zero, new Vector2(1.5f, 1.1f)).GetComponent<ToolInteractable>();
                SetBehaviors(microscope, HistologyCases().Select(entry => Analysis(entry.slide, entry.clue, $"{entry.label} slide reviewed; histology result added to the report.", $"slide_review_{entry.id}")).ToList());
            });
        }

        private static void InstallSpectrometerInteractions()
        {
            EditPrefab("Assets/Rooms/SpectrometerRoom.prefab", root =>
            {
                RemoveGenerated(root);
                Transform generated = NewRoot(root.transform);
                ToolInteractable analyzer = AddHitbox(generated, "CaseToxicologyAnalyzer", Vector3.zero, new Vector2(1.6f, 1.1f)).GetComponent<ToolInteractable>();
                var cases = new[]
                {
                    ("peripheral", "Assets/Items/CasePeripheralFemoralBlood.asset", "Assets/CluesData/PeripheralFemoralBloodResult.asset"),
                    ("gastric", "Assets/Items/GastricContents.asset", "Assets/CluesData/GastricContentsResult.asset"),
                    ("urine", "Assets/Items/UrineSpecimen.asset", "Assets/CluesData/UrineResult.asset"),
                    ("liver", "Assets/Items/LiverToxicologyTissue.asset", "Assets/CluesData/LiverToxicologyResult.asset"),
                    ("heart", "Assets/Items/HeartBlood.asset", "Assets/CluesData/HeartBloodResult.asset"),
                    ("kidney", "Assets/Items/KidneyToxicologyTissue.asset", "Assets/CluesData/KidneyToxicologyResult.asset"),
                    ("bile", "Assets/Items/BileSpecimen.asset", "Assets/CluesData/BileToxicologyResult.asset"),
                    ("vitreous", "Assets/Items/VitreousHumor.asset", "Assets/CluesData/VitreousChemistryResult.asset")
                };
                SetBehaviors(analyzer, cases.Select(entry => Analysis(Load<ItemSO>(entry.Item2), Load<ClueData>(entry.Item3), "Specimen consumed; toxicology result added to the report.", $"tox_analysis_{entry.Item1}")).ToList());
            });
        }

        private static void InstallOrganSpecimenInteractions()
        {
            AddOrganCollection("Gallbladder", ToolType.Syringe, "Assets/Items/BileSpecimen.asset", "bile", "Bile collected.");
            AddOrganCollection("Heart", ToolType.Syringe, "Assets/Items/HeartBlood.asset", "heart_blood", "Heart blood collected.");
            AddOrganCollection("Kidneys", ToolType.Scalpel, "Assets/Items/KidneyToxicologyTissue.asset", "kidney_tisue", "Kidney tissue collected for toxicology.");
            AddOrganCollection("Liver", ToolType.Scalpel, "Assets/Items/LiverToxicologyTissue.asset", "liver_tissue", "Liver tissue collected for toxicology.");
            AddOrganCollection("Stomach", ToolType.Syringe, "Assets/Items/GastricContents.asset", "gastric_content", "Gastric contents collected.");
            AddOrganCollection("UrinaryBladder", ToolType.Syringe, "Assets/Items/UrineSpecimen.asset", "urine", "Urine collected.");

            foreach (var histologyCase in HistologyCases().Where(entry => !entry.id.Contains("wound")))
                AddOrganCollection(histologyCase.organPrefab, ToolType.Scalpel, AssetDatabase.GetAssetPath(histologyCase.tissue), "", $"{histologyCase.label} tissue collected for histology.", $"histology_tissue_{histologyCase.id}");
        }

        private static void AddOrganCollection(string organPrefab, ToolType tool, string itemPath, string questId, string popup, string sharedKey = null)
        {
            string path = $"Assets/Organs/{organPrefab}.prefab";
            EditPrefab(path, root =>
            {
                ToolInteractable interactable = root.GetComponent<ToolInteractable>() ?? root.GetComponentInChildren<ToolInteractable>(true);
                if (interactable == null)
                    return;

                List<ToolBehaviorEntry> behaviors = GetBehaviors(interactable);
                ItemSO item = Load<ItemSO>(itemPath);
                if (item == null)
                    return;

                ToolBehaviorEntry existing = behaviors.FirstOrDefault(entry => entry.ItemToGive == item);
                if (existing != null)
                {
                    if (!string.IsNullOrEmpty(questId))
                    {
                        existing.Actions |= BehaviorType.CompleteQuest;
                        existing.QuestIDToComplete = questId;
                    }
                    existing.Actions |= BehaviorType.ShowTextPopup;
                    existing.TextPopupBody = popup;
                    existing.OneShot = true;
                    existing.OneShotSharedKey = sharedKey ?? $"specimen_{item.ItemID}";
                    SetBehaviors(interactable, behaviors);
                    return;
                }

                AddUniqueBehavior(behaviors, Collection(tool, item, questId, popup, sharedKey ?? $"specimen_{item.ItemID}"));
                SetBehaviors(interactable, behaviors);
            });
        }

        private static void InstallReportQuestBridge()
        {
            EditPrefab("Assets/UIPrefab/ReportPanel.prefab", root =>
            {
                if (root.GetComponent<ReportQuestBridge>() == null)
                    root.AddComponent<ReportQuestBridge>();
            });
        }

        private static void BuildOrganAccessPlaceholder()
        {
            GameObject root = new GameObject("AdditionalOrganAccessPlaceholder");
            RoomData roomData = Load<RoomData>("Assets/RoomData/OrganInvestigationRoom.asset");
            var organs = MissingOrganCases();
            for (int i = 0; i < organs.Length; i++)
            {
                var organ = organs[i];
                GameObject entry = NewPlaceholder($"{organ.label} Access", root.transform, new Vector3(-1.8f + (i % 4) * 1.2f, 1.1f - (i / 4) * 1.0f), new Vector2(0.9f, 0.65f), 0.35f);
                SubroomInteractable subroom = entry.AddComponent<SubroomInteractable>();
                subroom.SubroomData = roomData;
                subroom.OpenedContentPrefab = Load<GameObject>($"Assets/Organs/{organ.prefab}.prefab");
                OrganInvestigationEntry investigationEntry = entry.AddComponent<OrganInvestigationEntry>();
                SetPrivate(investigationEntry, "_organId", organ.id);
                SetPrivate(investigationEntry, "_specificOrganContentPrefab", subroom.OpenedContentPrefab);
                SetPrivate(investigationEntry, "_bodyObjectToHide", entry);
            }
            SaveStandalonePrefab(root, $"{PlaceholderDirectory}/AdditionalOrganAccessPlaceholder.prefab");
        }

        private static void BuildOrganHubPlaceholder()
        {
            GameObject root = new GameObject("AdditionalOrganHubPlaceholder");
            OrganInvestigationHubController controller = root.AddComponent<OrganInvestigationHubController>();
            IList slots = CreatePrivateList(controller, "_organSlots");
            var organs = MissingOrganCases();
            for (int i = 0; i < organs.Length; i++)
            {
                var organ = organs[i];
                GameObject entry = NewPlaceholder(organ.label, root.transform, new Vector3(-1.8f + (i % 4) * 1.2f, 1.1f - (i / 4) * 1.0f), new Vector2(0.9f, 0.65f), 0.35f);
                OrganHubEntryInteractable interactable = entry.AddComponent<OrganHubEntryInteractable>();
                SetPrivate(interactable, "_organId", organ.id);
                object slot = Activator.CreateInstance(slots.GetType().GetGenericArguments()[0]);
                SetField(slot, "OrganId", organ.id);
                SetField(slot, "RootObject", entry);
                slots.Add(slot);
                entry.SetActive(false);
            }
            SaveStandalonePrefab(root, $"{PlaceholderDirectory}/AdditionalOrganHubPlaceholder.prefab");

            EditPrefab("Assets/Rooms/OrganHubContent.prefab", hubRoot =>
            {
                Transform old = Find(hubRoot.transform, "AdditionalOrganHubPlaceholder");
                if (old != null)
                    UnityEngine.Object.DestroyImmediate(old.gameObject);
                PrefabUtility.InstantiatePrefab(Load<GameObject>($"{PlaceholderDirectory}/AdditionalOrganHubPlaceholder.prefab"), hubRoot.transform);
            });
        }

        private static void BuildHistologyProcessorPlaceholder()
        {
            GameObject root = NewPlaceholder("HistologyCaseProcessorPlaceholder", null, Vector3.zero, new Vector2(1.6f, 1.1f), 0.35f);
            ToolInteractable interactable = root.AddComponent<ToolInteractable>();
            SetBehaviors(interactable, HistologyCases().Select(entry => new ToolBehaviorEntry
            {
                RequiredTool = ToolType.CustomItem,
                RequiredItem = entry.tissue,
                ConsumeRequiredItemOnUse = true,
                Actions = BehaviorType.GiveItem | BehaviorType.CompleteQuest | BehaviorType.ShowTextPopup,
                ItemToGive = entry.slide,
                QuestIDToComplete = entry.quest,
                TextPopupBody = $"{entry.label} slide prepared.",
                OneShot = true,
                OneShotSharedKey = $"histology_prepare_{entry.id}"
            }).ToList());
            SaveStandalonePrefab(root, $"{PlaceholderDirectory}/HistologyCaseProcessorPlaceholder.prefab");

            EditPrefab("Assets/Rooms/Histology.prefab", roomRoot =>
            {
                RemoveGenerated(roomRoot);
                Transform generated = NewRoot(roomRoot.transform);
                PrefabUtility.InstantiatePrefab(Load<GameObject>($"{PlaceholderDirectory}/HistologyCaseProcessorPlaceholder.prefab"), generated);
            });
        }

        private static ToolBehaviorEntry Finding(ToolType tool, string quest, string popup, ClueData clue = null, string sharedKey = null)
        {
            BehaviorType actions = BehaviorType.ShowTextPopup;
            if (!string.IsNullOrEmpty(quest)) actions |= BehaviorType.CompleteQuest;
            if (clue != null) actions |= BehaviorType.UpdateReport;
            return new ToolBehaviorEntry
            {
                RequiredTool = tool,
                Actions = actions,
                QuestIDToComplete = quest,
                ClueToCollect = clue,
                TextPopupBody = popup,
                OneShot = true,
                OneShotSharedKey = sharedKey
            };
        }

        private static ToolBehaviorEntry Collection(ToolType tool, ItemSO item, string quest, string popup, string sharedKey)
        {
            BehaviorType actions = BehaviorType.GiveItem | BehaviorType.ShowTextPopup;
            if (!string.IsNullOrEmpty(quest)) actions |= BehaviorType.CompleteQuest;
            return new ToolBehaviorEntry
            {
                RequiredTool = tool,
                Actions = actions,
                ItemToGive = item,
                QuestIDToComplete = quest,
                TextPopupBody = popup,
                OneShot = true,
                OneShotSharedKey = sharedKey
            };
        }

        private static ToolBehaviorEntry Analysis(ItemSO item, ClueData clue, string popup, string sharedKey)
        {
            return new ToolBehaviorEntry
            {
                RequiredTool = ToolType.CustomItem,
                RequiredItem = item,
                ConsumeRequiredItemOnUse = true,
                Actions = BehaviorType.UpdateReport | BehaviorType.ShowTextPopup,
                ClueToCollect = clue,
                TextPopupBody = popup,
                OneShot = true,
                OneShotSharedKey = sharedKey
            };
        }

        private static void AddBodyFinding(Transform parent, string name, Vector3 position, string quest, string popup, ToolType tool)
        {
            AddHitbox(parent, name, position, new Vector2(0.45f, 0.45f), Finding(tool, quest, popup, null, $"quest_{quest}"));
        }

        private static void AddPairedFinding(Transform parent, string name, string quest, string popup, ToolType tool, Vector3 left, Vector3 right)
        {
            string sharedKey = $"quest_{quest}";
            AddHitbox(parent, $"{name}_Left", left, new Vector2(0.4f, 0.4f), Finding(tool, quest, popup, null, sharedKey));
            AddHitbox(parent, $"{name}_Right", right, new Vector2(0.4f, 0.4f), Finding(tool, quest, popup, null, sharedKey));
        }

        private static void AddCollection(Transform parent, string name, Vector3 position, ToolType tool, ItemSO item, string quest, string popup, string key)
        {
            AddHitbox(parent, name, position, new Vector2(0.4f, 0.4f), Collection(tool, item, quest, popup, key));
        }

        private static void AddPairedCollection(Transform parent, string name, Vector3 left, Vector3 right, ToolType tool, ItemSO item, string quest, string popup, string key)
        {
            AddCollection(parent, $"{name}_Left", left, tool, item, quest, popup, key);
            AddCollection(parent, $"{name}_Right", right, tool, item, quest, popup, key);
        }

        private static GameObject AddHitbox(Transform parent, string name, Vector3 position, Vector2 size, params ToolBehaviorEntry[] behaviors)
        {
            GameObject hitbox = NewPlaceholder(name, parent, position, size, 0.035f);
            ToolInteractable interactable = hitbox.AddComponent<ToolInteractable>();
            SetBehaviors(interactable, behaviors.ToList());
            return hitbox;
        }

        private static GameObject NewPlaceholder(string name, Transform parent, Vector3 position, Vector2 size, float alpha)
        {
            GameObject gameObject = new GameObject(name);
            if (parent != null)
                gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = position;
            SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            renderer.color = new Color(0.15f, 0.85f, 0.95f, alpha);
            renderer.sortingOrder = 100;
            BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
            collider.size = size;
            return gameObject;
        }

        private static void AddUniqueBehavior(List<ToolBehaviorEntry> behaviors, ToolBehaviorEntry entry)
        {
            bool duplicate = behaviors.Any(existing =>
                existing.RequiredTool == entry.RequiredTool &&
                existing.RequiredItem == entry.RequiredItem &&
                existing.ItemToGive == entry.ItemToGive &&
                existing.ClueToCollect == entry.ClueToCollect &&
                existing.QuestIDToComplete == entry.QuestIDToComplete);
            if (!duplicate)
                behaviors.Add(entry);
        }

        private static List<ToolBehaviorEntry> GetBehaviors(ToolInteractable interactable)
        {
            return (List<ToolBehaviorEntry>)BehaviorsField.GetValue(interactable) ?? new List<ToolBehaviorEntry>();
        }

        private static void SetBehaviors(ToolInteractable interactable, List<ToolBehaviorEntry> behaviors)
        {
            BehaviorsField.SetValue(interactable, behaviors);
            EditorUtility.SetDirty(interactable);
        }

        private static Transform NewRoot(Transform parent)
        {
            GameObject root = new GameObject(GeneratedRoot);
            root.transform.SetParent(parent, false);
            return root.transform;
        }

        private static void RemoveGenerated(GameObject root)
        {
            Transform generated = Find(root.transform, GeneratedRoot);
            if (generated != null)
                UnityEngine.Object.DestroyImmediate(generated.gameObject);
        }

        private static Transform Find(Transform root, string name)
        {
            return root.GetComponentsInChildren<Transform>(true).FirstOrDefault(item => item.name == name);
        }

        private static void EditPrefab(string path, Action<GameObject> edit)
        {
            if (Load<GameObject>(path) == null)
            {
                Debug.LogWarning($"[CaseInteractionInstaller] Missing prefab: {path}");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                edit(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void SaveStandalonePrefab(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static T Load<T>(string path) where T : UnityEngine.Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
                Debug.LogWarning($"[CaseInteractionInstaller] Missing asset: {path}");
            return asset;
        }

        private static void SetPrivate(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field?.SetValue(target, value);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            field?.SetValue(target, value);
        }

        private static IList CreatePrivateList(object target, string fieldName)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            IList list = (IList)Activator.CreateInstance(field.FieldType);
            field.SetValue(target, list);
            return list;
        }

        private static (string id, string label, string prefab)[] MissingOrganCases()
        {
            return new[]
            {
                ("brain", "Brain", "Brain"),
                ("adrenal_glands", "Adrenal Glands", "AdrenalGlands"),
                ("pituitary", "Pituitary", "Pituitary"),
                ("prostate", "Prostate", "Prostate"),
                ("spleen", "Spleen", "Spleen"),
                ("testes", "Testes", "Testes"),
                ("thyroid", "Thyroid", "Thyroid")
            };
        }

        private static (string id, string label, string organPrefab, ItemSO tissue, ItemSO slide, ClueData clue, string quest)[] HistologyCases()
        {
            return new[]
            {
                HistologyCase("brain", "Brain", "Brain", "BrainTissue", "BrainHistologySlide", "BrainHistology", "brain_slide"),
                HistologyCase("heart", "Heart", "Heart", "HeartTissue", "HeartHistologySlide", "HeartHistology", "heart_slide"),
                HistologyCase("lungs", "Lung", "Lungs", "LungsTissue", "LungsHistologySlide", "LungsHistology", "lung_slide"),
                HistologyCase("liver", "Liver", "Liver", "LiverTissue", "LiverHistologySlide", "LiverHistology", "liver_slide"),
                HistologyCase("kidneys", "Kidney", "Kidneys", "KidneysTissue", "KidneysHistologySlide", "KidneysHistology", "kidney_slide"),
                HistologyCase("pancreas", "Pancreas", "Pancreas", "PancreasTissue", "PancreasHistologySlide", "PancreasHistology", "pancreas_slide"),
                HistologyCase("adrenal", "Adrenal", "AdrenalGlands", "AdrenalGlandsTissue", "AdrenalGlandsHistologySlide", "AdrenalGlandsHistology", "adrenal_slide"),
                HistologyCase("thyroid", "Thyroid", "Thyroid", "ThyroidTissue", "ThyroidHistologySlide", "ThyroidHistology", "thyroid_slide"),
                HistologyCase("facial_wound", "Facial wound", "", "FacialWoundTissue", "FacialWoundTissueSlide", "FacialWoundHistologyResult", "facial_wound_slide"),
                HistologyCase("forearm_wound", "Forearm contusion", "", "ForearmContusionTissue", "ForearmContusionTissueSlide", "ForearmContusionHistologyResult", "forearm_contusion_slide")
            };
        }

        private static (string id, string label, string organPrefab, ItemSO tissue, ItemSO slide, ClueData clue, string quest) HistologyCase(
            string id, string label, string organPrefab, string tissue, string slide, string clue, string quest)
        {
            return (id, label, organPrefab,
                Load<ItemSO>($"Assets/Items/{tissue}.asset"),
                Load<ItemSO>($"Assets/Items/{slide}.asset"),
                Load<ClueData>($"Assets/CluesData/{clue}.asset"), quest);
        }
    }
}
