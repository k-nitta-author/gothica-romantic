using System.Collections.Generic;
using System.Data.Common;
using Godot;
using Godot.Collections;

namespace Okkult.Component
{
    public partial class BlackBoard : Node
    {

        [Export]
        public Godot.Collections.Dictionary<string, Variant> Data = new Godot.Collections.Dictionary<string, Variant>();

        public static BattleStage CurrentBattleStage { get; set; }

        private static Hud hud { get; set; }

        private static Stage Main { get; set; }

        public override void _Ready()
        {
        }

        public static void SetMainStage(Stage stage)
        {
            Main = stage;
        }

    }
}