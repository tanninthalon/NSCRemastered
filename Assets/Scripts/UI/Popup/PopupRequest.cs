using System;
using UnityEngine;

namespace NSC.UI.Popup
{
    [Serializable]
    public class PopupRequest
    {
        public PopupKind Kind = PopupKind.Neutral;
        public string Title;

        [TextArea(2, 4)]
        public string Body;

        public Sprite Icon;
        public float Duration = 2.5f;
    }
}
