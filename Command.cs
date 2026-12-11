using CommandHelp;
using System.Collections.Generic;
using tContentPatch;

namespace Skil
{
    /// <summary>
    /// 模组入口: 向 tPlainModLoader 注册指令树
    /// 1.4.6 版本中 GetCO_OutputCOList 需要额外传入提示文本参数, 因此调用方式与旧版不同
    /// </summary>
    public class Command : Mod
    {
        public override List<CommandObject> GetCommands()
        {
            List<CommandObject> cos = new List<CommandObject>();

            CommandObject root = new CommandObject("midi_player");
            root.SubCommand.Add(tContentPatch.Command.Utils.GetCO_OutputCOList(root.SubCommand, "输出指令列表"));

            root.SubCommand.AddRange(Content.SkilListControl1.GetCO());

            cos.Add(root);
            return cos;
        }
    }
}
