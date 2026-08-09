using UnityEngine;
using UnityEngine.EventSystems;

namespace NSC.UI.Report
{
    public class ReportMannerOfDeathClickTarget : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private MannerOfDeath _mannerOfDeath = MannerOfDeath.Unknown;

        public void Configure(MannerOfDeath mannerOfDeath)
        {
            _mannerOfDeath = mannerOfDeath;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || ReportManager.Instance == null)
                return;

            ReportManager.Instance.SetMannerOfDeath(_mannerOfDeath);
        }
    }
}
