using Microsoft.Xna.Framework.Graphics;
using Skil.Utils;
using System;
using tContentPatch.Content.UI;

namespace Skil.Content.UI
{
    internal class UIItemSwitchBind : UIItemMouseText, IBindUIAVal<bool>
    {
        private UISwitch ui_s = null;

        public UIItemSwitchBind(GetSetReset<bool> gsr, Texture2D ico = null, string text = null) : base(ico, text)
        {
            ui_s = new UISwitch();
            ui_s.Height.Precent = 1f;
            ui_s.HAlign = 1f;
            ui_s.VAlign = 0.5f;

            // 1. 将 OnValUpdate 替换为正确的 OnIsCheckChanged
            ui_s.OnIsCheckChanged = v => OnUIUpdate?.Invoke(v);

            Append(ui_s);

            BindUIAVal.Bind(gsr, this);
        }

        public event Action<bool> OnUIUpdate;

        // 2. 将 ui_s.SetVal(v) 替换为直接设置 IsChecked 属性
        public void SetUIVal(bool v) => ui_s.IsChecked = v;
    }
}