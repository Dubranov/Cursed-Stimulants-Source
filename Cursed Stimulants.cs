// Copyright (C)
// See LICENSE file for extended copyright information.
// This file is part of the repository from .

using ModShardLauncher;
using ModShardLauncher.Mods;
using UndertaleModLib.Models;

namespace Cursed_Stimulants
{
    public class Cursed_Stimulants : Mod
    {
        public override string Author => "LoIYver";
        public override string Name => "Cursed Stimulants";
        public override string Description => "Potent boons. Cruel aftereffects";
        public override string Version => "1.0.0";
        public override string TargetVersion => "0.9.4.18";

        public override void PatchMod()
        {
            // Функции которые позволяют обходить заголовок-определение таблиц и определять длину заголовка, даже если добавятся новые колонки, то мод не сломается
            Msl.AddFunction(
                ModFiles.GetCode("gml_GlobalScript_scr_cs_table_row_generator.gml"),
                "scr_cs_table_row_generator"
            );

            Msl.AddFunction(
                ModFiles.GetCode("gml_GlobalScript_scr_cursed_stimulants_textloader.gml"),
                "scr_cursed_stimulants_textloader"
            );

            Msl.LoadAssemblyAsString("gml_Object_o_textLoader_Other_25")
                .MatchFrom("pushglb.v global.attribute_order_all_without_damage\r\ncall.i ds_list_add(argc=16)\r\npopz.v")
                .InsertBelow("call.i gml_Script_scr_cursed_stimulants_textloader(argc=0)\r\npopz.v")
                .Save();

            //everdra
            //everdra::inv
            // Свойства предмета как такого (вес, стоимость и тд, в отдельном файле рядом с определителем кол-ва колонок в таблице)
          
            Msl.AddObject(
            name: "o_inv_everdra",
            spriteName: "s_inv_everdra",
            parentName: "o_inv_consum",
            isVisible: true,
            isPersistent: true,
            isAwake: true,
            collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // everdra::buff
            Msl.AddObject(
            name: "o_b_drug_everdra",
            spriteName: "s_b_drug_everdra",
            parentName: "o_b_drugs",
            isVisible: true,
            isPersistent: true,
            isAwake: true,
            collisionShapeFlags: CollisionShapeFlags.Circle
            );
            var tempSprite = Msl.GetSprite("s_b_drug_everdra");
            tempSprite.OriginX = 13; // необходимая изначальная координата
            tempSprite.OriginY = 13; // необходимая изначальная координата

            // everdra::debuff
            Msl.AddObject(
            name: "o_db_drug_everdra",
            spriteName: "s_db_drug_everdra",
            parentName: "o_db_drugs",
            isVisible: true,
            isPersistent: true,
            isAwake: true,
            collisionShapeFlags: CollisionShapeFlags.Circle
            );
            var tempSprite_db = Msl.GetSprite("s_db_drug_everdra");
            tempSprite_db.OriginX = 13; // необходимая изначальная координата
            tempSprite_db.OriginY = 13; // необходимая изначальная координата

            Msl.AddNewEvent("o_db_drug_everdra", "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();\r\n", EventType.Create, 0);
            Msl.AddNewEvent(
                "o_db_drug_everdra",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    ds_map_add(other.data, \"Health_Restoration\", -4);\r\n    ds_map_add(other.data, \"MP_Restoration\", -5);\r\n    ds_map_add(other.data, \"max_mp\", -10);\r\n    ds_map_add(other.data, \"Fortitude\", -10);\r\n    ds_map_add(other.data, \"Stun_Resistance\", -7);\r\n    ds_map_add(other.data, \"Morale_Change\", -0.05);\r\n}",
                EventType.Alarm,
                2
            );

            // описание баффа
            string tableEffects = Msl.GetStringGMLFromFile("gml_GlobalScript_table_effects");

            const string buffNameEnd =
                "\";buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;\"";

            const string buffDescEnd =
                "\";buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;\"";

            const string everdraBuffName =
                "\"o_b_drug_everdra;Эвердра;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;\", ";

            const string everdraAftermathName =
                "\"o_db_drug_everdra;Последствия Эвердры;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;Everdra Aftermath;\", ";

            const string everdraBuffDesc =
                "\"o_b_drug_everdra;Приводит к ~r~последствиям~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;\", ";

            if (!tableEffects.Contains(buffNameEnd))
                throw new Exception("Cursed Stimulants: buffNameEnd marker not found in table_effects");

            if (!tableEffects.Contains(buffDescEnd))
                throw new Exception("Cursed Stimulants: buffDescEnd marker not found in table_effects");

            tableEffects = tableEffects.Replace(
                buffNameEnd,
                everdraBuffName + everdraAftermathName + buffNameEnd
            );

            tableEffects = tableEffects.Replace(
                buffDescEnd,
                everdraBuffDesc + buffDescEnd
            );

            Msl.SetStringGMLInFile(tableEffects, "gml_GlobalScript_table_effects");

            // описание предмета
            string tableItems = Msl.GetStringGMLFromFile("gml_GlobalScript_table_items");

            const string consumNameEnd =
                "\";consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;\"";

            const string consumMidEnd =
                "\";consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;\"";

            const string consumDescEnd =
                "\";consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;\"";

            const string everdraConsumName =
                "\"everdra;Эвердра;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;Everdra;\", ";

            const string everdraConsumMid =
                "\"everdra;Даёт эффект ~lg~Эвердры~/~ на ~y~1440~/~ ходов:##~lg~+15%~/~ к сопротивлению силам природы#~lg~+15%~/~ к сопротивлению магии#~lg~+5%~/~ к сопротивлению контролю#~lg~+5%~/~ к регенерации энергии#~lg~+5%~/~ к стойкости#~lg~-5%~/~ к времени восстановления способностей##Употребление чревато ~r~последствиями~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns:##~lg~+15%~/~ Nature Resistance#~lg~+15%~/~ Magic Resistance#~lg~+5%~/~ Control Resistance#~lg~+5%~/~ Energy Restoration#~lg~+5%~/~ Fortitude#~lg~-5%~/~ Cooldown Duration##Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Everdra~/~ effect for ~y~1440~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;\", ";

            const string everdraConsumDesc =
                "\"everdra;Роса Вечнодрева мгновенно кристаллизуется на воздухе, отталкивая направленную на неё магию. Если проглотить даже один лист, этот эффект расползается по телу вместе с кровью, превращая плоть в живой оберег.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;Everdree dew crystallizes instantly when exposed to air, repelling magic directed at it. When even a single leaf is swallowed, this effect spreads through the blood, turning flesh into a living ward.;\", ";

            if (!tableItems.Contains(consumNameEnd))
                throw new Exception("Cursed Stimulants: consumNameEnd marker not found in table_items");

            if (!tableItems.Contains(consumMidEnd))
                throw new Exception("Cursed Stimulants: consumMidEnd marker not found in table_items");

            if (!tableItems.Contains(consumDescEnd))
                throw new Exception("Cursed Stimulants: consumDescEnd marker not found in table_items");

            tableItems = tableItems.Replace(consumNameEnd, everdraConsumName + consumNameEnd);
            tableItems = tableItems.Replace(consumMidEnd, everdraConsumMid + consumMidEnd);
            tableItems = tableItems.Replace(consumDescEnd, everdraConsumDesc + consumDescEnd);

            Msl.SetStringGMLInFile(tableItems, "gml_GlobalScript_table_items");

            //everdra::table+events
            /* Таблица предметов получила больше колонок, теперь InjectTableItemStats не работает
             * Msl.InjectTableItemStats(
                id: "everdra",
                Material: Msl.ItemStatsMaterial.organic,
                Weight: Msl.ItemStatsWeight.VeryLight,
                Price: 240,
                Cat: Msl.ItemStatsCategory.drug,
                Subcat: Msl.ItemStatsSubcategory.none,
                Thirsty: 8,
                Intoxication: 8,
                tags: Msl.ItemStatsTags.common
            );*/

            Msl.AddNewEvent("o_inv_everdra", "event_inherited();\r\nscr_consum_atr(\"everdra\");\r\ndrop_gui_sound = snd_bread_drop;\r\npickup_sound = snd_bread_pick;", EventType.Create, 0);
            Msl.AddNewEvent("o_inv_everdra", "event_inherited();\r\nscr_effect_create(o_b_drug_everdra, 1440);\r\nscr_random_speech(\"useDrug\");", EventType.Other, 24);


            // everdra::loot
            Msl.AddObject(
            name: "o_loot_everdra",
            spriteName: "s_loot_everdra",
            parentName: "o_consument_loot",
            isVisible: true,
            isPersistent: false,
            isAwake: true,
            collisionShapeFlags: CollisionShapeFlags.Circle
            );
            Msl.AddNewEvent("o_loot_everdra", "event_inherited();\r\ninv_object = o_inv_everdra;\r\nnumber = 0;", EventType.Create, 0);

            // everdra::buff events
            Msl.AddNewEvent("o_b_drug_everdra", "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();", EventType.Create, 0);
            Msl.AddNewEvent("o_b_drug_everdra", "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    __dsDebuggerMapClear(other.data);\r\n\r\n    ds_map_add(other.data, \"MP_Restoration\", 5);\r\n    ds_map_add(other.data, \"Cooldown_Reduction\", -5);\r\n    ds_map_add(other.data, \"Fortitude\", 5);\r\n    ds_map_add(other.data, \"Nature_Resistance\", 15);\r\n    ds_map_add(other.data, \"Magic_Resistance\", 15);\r\n    ds_map_add(other.data, \"Stun_Resistance\", 5);\r\n}", EventType.Alarm, 2);
            Msl.AddNewEvent(
                "o_b_drug_everdra",
                "event_inherited();\r\n\r\nif (duration <= 0)\r\n    scr_effect_create(o_db_drug_everdra, 600, target, target);",
                EventType.Destroy,
                0
            );

            // everdra::traders

            // Brynn alchemist - rare general access
            Msl.LoadGML("gml_Object_o_npc_alchemist_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 15)\r\n    ds_list_add(selling_loot_object, o_inv_everdra, 1);")
                .Save();

            // Brynn elven merchant - specialized access
            Msl.LoadGML("gml_Object_o_npc_merchant_elf_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 25)\r\n    ds_list_add(selling_loot_object, o_inv_everdra, 1);")
                .Save();

            // Criminal syndicate drug dealer - better black market access
            Msl.LoadGML("gml_Object_o_npc_drugdealer_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 25)\r\n    ds_list_add(selling_loot_object, o_inv_everdra, 1);")
                .Save();


            // Brynn Jibei merchant / port elf - specialized access
            Msl.LoadGML("gml_Object_o_npc_merchant_jibei_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 25)\r\n    ds_list_add(selling_loot_object, o_inv_everdra, 1);")
                .Save();


            //Kvirath
            PatchKvirath();

            //Norrheim Milk
            PatchNorrheimMilk();

            //Semigrad Wax
            PatchSemigradWax();

            //Axonian gran
            PatchAxonianGran();

            //Leif Caravan Stock
            PatchLeifCaravanStock();

            //Patch Loot Sprite Origins
            PatchSpriteOrigins();
        }
        private void PatchKvirath()
        {
            // ============================================================
            // KVIRATH / КВИРАТХ
            // ============================================================

            // !!! ВАЖНО !!!
            const int KVIRATH_BUFF_DURATION_TODO_REPLACE = 1000;
            const int KVIRATH_AFTERMATH_DURATION_TODO_REPLACE = 500;

            // ============================================================
            // 1. OBJECTS
            // Сначала создаём все объекты, чтобы ивенты ниже уже могли
            // безопасно ссылаться на o_inv_kvirath / o_b_drug_kvirath /
            // o_db_drug_kvirath.
            // ============================================================

            // kvirath::inv
            Msl.AddObject(
                name: "o_inv_kvirath",
                spriteName: "s_inv_kvirath",
                parentName: "o_inv_consum",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // kvirath::loot
            Msl.AddObject(
                name: "o_loot_kvirath",
                spriteName: "s_loot_kvirath",
                parentName: "o_consument_loot",
                isVisible: true,
                isPersistent: false,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // kvirath::buff
            Msl.AddObject(
                name: "o_b_drug_kvirath",
                spriteName: "s_b_drug_kvirath",
                parentName: "o_b_drugs",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            var kvirathBuffSprite = Msl.GetSprite("s_b_drug_kvirath");
            kvirathBuffSprite.OriginX = 13;
            kvirathBuffSprite.OriginY = 13;

            // kvirath::debuff / aftermath
            Msl.AddObject(
                name: "o_db_drug_kvirath",
                spriteName: "s_db_drug_kvirath",
                parentName: "o_db_drugs",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            var kvirathDebuffSprite = Msl.GetSprite("s_db_drug_kvirath");
            kvirathDebuffSprite.OriginX = 13;
            kvirathDebuffSprite.OriginY = 13;

            // ============================================================
            // 2. EVENTS
            // Все объекты уже созданы выше.
            // ============================================================

            // kvirath::inv Create
            Msl.AddNewEvent(
                "o_inv_kvirath",
                "event_inherited();\r\nscr_consum_atr(\"kvirath\");\r\ndrop_gui_sound = snd_item_meat_drop;\r\npickup_sound = snd_item_meat_pick;",
                EventType.Create,
                0
            );

            // kvirath::inv Other 24
            Msl.AddNewEvent(
                "o_inv_kvirath",
                "event_inherited();\r\nscr_effect_create(o_b_drug_kvirath, " + KVIRATH_BUFF_DURATION_TODO_REPLACE + ");\r\nscr_random_speech(\"useDrug\");",
                EventType.Other,
                24
            );

            // kvirath::loot Create
            Msl.AddNewEvent(
                "o_loot_kvirath",
                "event_inherited();\r\ninv_object = o_inv_kvirath;\r\nnumber = 0;",
                EventType.Create,
                0
            );

            // kvirath::buff Create
            Msl.AddNewEvent(
                "o_b_drug_kvirath",
                "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();",
                EventType.Create,
                0
            );

            // kvirath::buff Alarm 2
            Msl.AddNewEvent(
                "o_b_drug_kvirath",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    __dsDebuggerMapClear(other.data);\r\n\r\n    ds_map_add(other.data, \"Crit_Avoid\", 10);\r\n    ds_map_add(other.data, \"Fortitude\", 15);\r\n    ds_map_add(other.data, \"Poison_Resistance\", 33);\r\n    ds_map_add(other.data, \"Caustic_Resistance\", 33);\r\n    ds_map_add(other.data, \"Immunity_Change\", 0.5);\r\n    ds_map_add(other.data, \"Pain_Resistance\", 10);\r\n    ds_map_add(other.data, \"Damage_Received\", -3);\r\n    ds_map_add(other.data, \"Toxicity_Resistance\", 25);\r\n    ds_map_add(other.data, \"Bleeding_Resistance\", 10);\r\n}",
                EventType.Alarm,
                2
            );

            // kvirath::buff Destroy
            Msl.AddNewEvent(
                "o_b_drug_kvirath",
                "event_inherited();\r\n\r\nif (duration <= 0)\r\n    scr_effect_create(o_db_drug_kvirath, " + KVIRATH_AFTERMATH_DURATION_TODO_REPLACE + ", target, target);",
                EventType.Destroy,
                0
            );

            // kvirath::debuff Create
            Msl.AddNewEvent(
                "o_db_drug_kvirath",
                "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();",
                EventType.Create,
                0
            );

            // kvirath::debuff Alarm 2
            // По образцу Никкафа и Эвердры здесь НЕ делаем __dsDebuggerMapClear(other.data).
            Msl.AddNewEvent(
                "o_db_drug_kvirath",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    ds_map_add(other.data, \"Health_Restoration\", -4);\r\n    ds_map_add(other.data, \"Fortitude\", -20);\r\n    ds_map_add(other.data, \"Pain_Resistance\", -20);\r\n    ds_map_add(other.data, \"Immunity_Change\", -0.25);\r\n    ds_map_add(other.data, \"Toxicity_Resistance\", -40);\r\n    ds_map_add(other.data, \"Morale_Change\", -0.1);\r\n    ds_map_add(other.data, \"Damage_Received\", 10);\r\n}",
                EventType.Alarm,
                2
            );

            // ============================================================
            // 3. TABLE_EFFECTS
            // Названия баффа, отходняка и описание баффа.
            // Статы в buff_desc не дублируем: игра сама покажет other.data.
            // ============================================================

            string tableEffects = Msl.GetStringGMLFromFile("gml_GlobalScript_table_effects");

            const string kvirathBuffNameEnd =
                "\";buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;\"";

            const string kvirathBuffDescEnd =
                "\";buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;\"";

            const string kvirathBuffName =
                "\"o_b_drug_kvirath;Квиратх;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;\", ";

            const string kvirathAftermathName =
                "\"o_db_drug_kvirath;Последствия Квиратха;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;Kvirath Aftermath;\", ";

            const string kvirathBuffDesc =
                "\"o_b_drug_kvirath;Приводит к ~r~последствиям~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;Leads to an unpleasant ~r~Aftermath~/~.;\", ";

            if (!tableEffects.Contains(kvirathBuffNameEnd))
                throw new Exception("Cursed Stimulants: buffNameEnd marker not found in table_effects");

            if (!tableEffects.Contains(kvirathBuffDescEnd))
                throw new Exception("Cursed Stimulants: buffDescEnd marker not found in table_effects");

            tableEffects = tableEffects.Replace(
                kvirathBuffNameEnd,
                kvirathBuffName + kvirathAftermathName + kvirathBuffNameEnd
            );

            tableEffects = tableEffects.Replace(
                kvirathBuffDescEnd,
                kvirathBuffDesc + kvirathBuffDescEnd
            );

            Msl.SetStringGMLInFile(tableEffects, "gml_GlobalScript_table_effects");

            // ============================================================
            // 4. TABLE_ITEMS
            // Название предмета, механическое описание и lore.
            // Внутри текстов НЕ использовать ;
            // ============================================================

            string tableItems = Msl.GetStringGMLFromFile("gml_GlobalScript_table_items");

            const string kvirathConsumNameEnd =
                "\";consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;\"";

            const string kvirathConsumMidEnd =
                "\";consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;\"";

            const string kvirathConsumDescEnd =
                "\";consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;\"";

            const string kvirathConsumName =
                "\"kvirath;Квиратх;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;Kvirath;\", ";

            const string kvirathConsumMid =
                "\"kvirath;Даёт эффект ~lg~Квиратха~/~ на ~y~1000~/~ ходов:##~lg~+33%~/~ к сопр. яду#~lg~+33%~/~ к сопр. кислоте#~lg~+25%~/~ к сопр. интоксикации#~lg~+0.5%~/~ к изм. иммунитета#~lg~+15%~/~ к стойкости#~lg~+10%~/~ к сопр. боли#~lg~+10%~/~ к Избеганию критов#~lg~+10%~/~ к сопр. кровотечению#~lg~-3%~/~ к получаемому урону##Употребление чревато ~r~последствиями~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns:##~lg~+33%~/~ Poison Resistance#~lg~+33%~/~ Caustic Resistance#~lg~+25%~/~ Intoxication Resistance#~lg~+0.5%~/~ Immunity Change#~lg~+15%~/~ Fortitude#~lg~+10%~/~ Pain Resistance#~lg~+10%~/~ Crit Avoidance#~lg~+10%~/~ Bleeding Resistance#~lg~-3%~/~ Damage Received##Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;Grants the ~lg~Kvirath~/~ effect for ~y~1000~/~ turns. Using it leads to unpleasant ~r~Aftermath~/~.;\", ";
            
            const string kvirathConsumDesc =
                "\"kvirath;Квиратх: не противоядие, а прирученный яд. Густой зелёный сгусток, всё ещё хранящий отраву самки ползунов. Обработка делает её яд медленным и вязким: он запирает тело изнутри, делая кровь враждебной для других ядов и кислот. Но союз жизни и смерти недолговечен: когда Квиратх отпускает, тело уже не отличает врага от себя, и собственная защита начинает разрушать хозяина.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;Kvirath is not an antidote, but a tamed poison. A thick green clot that still holds the venom of a crawler broodmother. Processing makes its venom slow and viscous: it locks the body from within, turning the blood hostile to other poisons and acids. But the union of life and death is short-lived: when Kvirath wears off, the body can no longer tell foe from self, and its own defenses begin to destroy the host.;\", ";
            
            if (!tableItems.Contains(kvirathConsumNameEnd))
                throw new Exception("Cursed Stimulants: consumNameEnd marker not found in table_items");

            if (!tableItems.Contains(kvirathConsumMidEnd))
                throw new Exception("Cursed Stimulants: consumMidEnd marker not found in table_items");

            if (!tableItems.Contains(kvirathConsumDescEnd))
                throw new Exception("Cursed Stimulants: consumDescEnd marker not found in table_items");

            tableItems = tableItems.Replace(
                kvirathConsumNameEnd,
                kvirathConsumName + kvirathConsumNameEnd
            );

            tableItems = tableItems.Replace(
                kvirathConsumMidEnd,
                kvirathConsumMid + kvirathConsumMidEnd
            );

            tableItems = tableItems.Replace(
                kvirathConsumDescEnd,
                kvirathConsumDesc + kvirathConsumDescEnd
            );

            Msl.SetStringGMLInFile(tableItems, "gml_GlobalScript_table_items");

            // ============================================================
            // 5. TRADER
            // Обычный расходник добавляем в selling_loot_object.
            // Не используем singular_stock_list.
            // Не вызываем второй scr_selling_loot_object.
            // ============================================================

            // Brynn alchemist - rare general access
            Msl.LoadGML("gml_Object_o_npc_alchemist_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 15)\r\n    ds_list_add(selling_loot_object, o_inv_kvirath, 1);")
                .Save();

            // Brynn elven merchant - specialized access
            Msl.LoadGML("gml_Object_o_npc_merchant_elf_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 20)\r\n    ds_list_add(selling_loot_object, o_inv_kvirath, 1);")
                .Save();

            // Criminal syndicate drug dealer - better black market access
            Msl.LoadGML("gml_Object_o_npc_drugdealer_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 25)\r\n    ds_list_add(selling_loot_object, o_inv_kvirath, 1);")
                .Save();

            // Brynn Jibei merchant / port elf - specialized access
            Msl.LoadGML("gml_Object_o_npc_merchant_jibei_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 20)\r\n    ds_list_add(selling_loot_object, o_inv_kvirath, 1);")
                .Save();
        }

        private void PatchNorrheimMilk()
        {
            // ============================================================
            // NORRHEIM MILK / НОРРХЕЙМСКОЕ МОЛОКО
            // Also known as Halveig Serum / Хальвейгская сыворотка
            // ============================================================

            const int NORRHEIM_MILK_BUFF_DURATION = 33;
            const int NORRHEIM_MILK_AFTEREFFECT_DURATION = 2100;

            // ============================================================
            // 1. OBJECTS
            // Сначала создаём все объекты, чтобы ивенты ниже уже могли
            // безопасно ссылаться на o_inv_norrheim_milk /
            // o_b_drug_norrheim_milk / o_b_drug_norrheim_milk_aftereffect.
            // ============================================================

            // norrheim_milk::inv
            Msl.AddObject(
                name: "o_inv_norrheim_milk",
                spriteName: "s_inv_norrheim_milk",
                parentName: "o_inv_dishes_beverage",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // norrheim_milk::loot
            Msl.AddObject(
                name: "o_loot_norrheim_milk",
                spriteName: "s_loot_norrheim_milk",
                parentName: "o_consument_loot",
                isVisible: true,
                isPersistent: false,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // norrheim_milk::buff
            Msl.AddObject(
                name: "o_b_drug_norrheim_milk",
                spriteName: "s_b_drug_norrheim_milk",
                parentName: "o_b_drugs",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            var norrheimMilkBuffSprite = Msl.GetSprite("s_b_drug_norrheim_milk");
            norrheimMilkBuffSprite.OriginX = 13;
            norrheimMilkBuffSprite.OriginY = 13;

            // norrheim_milk::positive aftereffect
            // Использует ту же иконку, чтобы не плодить лишний спрайт.
            Msl.AddObject(
                name: "o_b_drug_norrheim_milk_aftereffect",
                spriteName: "s_b_drug_norrheim_milk_aftereffect",
                parentName: "o_b_drugs",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            var norrheimMilkAfterBuffSprite = Msl.GetSprite("s_b_drug_norrheim_milk_aftereffect");
            norrheimMilkAfterBuffSprite.OriginX = 13;
            norrheimMilkAfterBuffSprite.OriginY = 13;

            // norrheim_milk::empty inv
            Msl.AddObject(
                name: "o_inv_norrheim_milk_empty",
                spriteName: "s_inv_norrheim_milk_empty",
                parentName: "o_inv_dishes_bottle",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // norrheim_milk::water inv
            Msl.AddObject(
                name: "o_inv_norrheim_milk_water",
                spriteName: "s_inv_norrheim_milk_water",
                parentName: "o_inv_bottle_water_bottle",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // norrheim_milk::empty loot
            Msl.AddObject(
                name: "o_loot_norrheim_milk_empty",
                spriteName: "s_loot_norrheim_milk_empty",
                parentName: "o_consument_loot",
                isVisible: true,
                isPersistent: false,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // norrheim_milk::water loot
            Msl.AddObject(
                name: "o_loot_norrheim_milk_water",
                spriteName: "s_loot_norrheim_milk_water",
                parentName: "o_consument_loot",
                isVisible: true,
                isPersistent: false,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // ============================================================
            // 2. EVENTS
            // ============================================================

            // norrheim_milk::inv Create
            Msl.AddNewEvent(
                "o_inv_norrheim_milk",
                "event_inherited();\r\nscr_consum_atr(\"norrheim_milk\");\r\ndrop_gui_sound = snd_gui_drop_potion;\r\npickup_sound = snd_gui_pick_potion;\r\nis_medicine = true;",
                EventType.Create,
                0
            );

            // norrheim_milk::buff Other 10
            // Восполняет 2% максимального здоровья каждый ход, по образцу Silverleaf.
            Msl.AddNewEvent(
                "o_b_drug_norrheim_milk",
                "event_inherited();\r\n\r\nwith (target)\r\n    scr_restore_hp(id, 0.02 * max_hp, scr_id_get_name(other.id));",
                EventType.Other,
                10
            );

            // norrheim_milk::inv Other 24
            Msl.AddNewEvent(
                "o_inv_norrheim_milk",
                "event_inherited();\r\nscr_effect_create(o_b_drug_norrheim_milk, " + NORRHEIM_MILK_BUFF_DURATION + ");\r\naudio_play_sound(snd_gui_drink_potion, 3, 0);\r\nscr_random_speech(\"useDrug\");",
                EventType.Other,
                24
            );

            // norrheim_milk::loot Create
            Msl.AddNewEvent(
                "o_loot_norrheim_milk",
                "event_inherited();\r\ninv_object = o_inv_norrheim_milk;\r\nnumber = 0;",
                EventType.Create,
                0
            );

            // norrheim_milk::buff Create
            Msl.AddNewEvent(
                "o_b_drug_norrheim_milk",
                "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();",
                EventType.Create,
                0
            );

            // norrheim_milk::buff Alarm 2
            Msl.AddNewEvent(
                "o_b_drug_norrheim_milk",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    __dsDebuggerMapClear(other.data);\r\n\r\n    ds_map_add(other.data, \"Healing_Received\", 33);\r\n    ds_map_add(other.data, \"Damage_Received\", -4);\r\n}",
                EventType.Alarm,
                2
            );

            // norrheim_milk::buff Destroy
            // Вместо негативного отходняка создаёт положительный длительный отклик.
            Msl.AddNewEvent(
                "o_b_drug_norrheim_milk",
                "event_inherited();\r\n\r\nif (duration <= 0)\r\n    scr_effect_create(o_b_drug_norrheim_milk_aftereffect, " + NORRHEIM_MILK_AFTEREFFECT_DURATION + ", target, target);",
                EventType.Destroy,
                0
            );

            // norrheim_milk::aftereffect Create
            Msl.AddNewEvent(
                "o_b_drug_norrheim_milk_aftereffect",
                "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();",
                EventType.Create,
                0
            );

            // norrheim_milk::aftereffect Alarm 2
            Msl.AddNewEvent(
                "o_b_drug_norrheim_milk_aftereffect",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    ds_map_add(other.data, \"max_hp\", 10);\r\n    ds_map_add(other.data, \"Health_Restoration\", 8);\r\n    ds_map_add(other.data, \"Healing_Received\", 10);\r\n    ds_map_add(other.data, \"Lifesteal\", 2);\r\n}",
                EventType.Alarm,
                2
            );

            // norrheim_milk::empty inv Create
            Msl.AddNewEvent(
                "o_inv_norrheim_milk_empty",
                "event_inherited();\r\nscr_consum_atr(\"bottle\");\r\ndrop_gui_sound = snd_gui_drop_potion;\r\npickup_sound = snd_gui_pick_potion;\r\nis_execute = false;",
                EventType.Create,
                0
            );

            // norrheim_milk::empty inv Other 10
            Msl.AddNewEvent(
                "o_inv_norrheim_milk_empty",
                "event_inherited();",
                EventType.Other,
                10
            );

            // norrheim_milk::water inv Create
            Msl.AddNewEvent(
                "o_inv_norrheim_milk_water",
                "event_inherited();\r\nscr_consum_atr(\"bottle_water\");\r\ncharge = 2;\r\ndrop_gui_sound = snd_gui_drop_potion;\r\npickup_sound = snd_gui_pick_potion;\r\ndishes_object = o_inv_norrheim_milk_empty;\r\nsec_charge = charge;\r\nmax_charge = charge;",
                EventType.Create,
                0
            );

            // norrheim_milk::water inv Other 10
            Msl.AddNewEvent(
                "o_inv_norrheim_milk_water",
                "event_inherited();",
                EventType.Other,
                10
            );

            // norrheim_milk::empty loot Create
            Msl.AddNewEvent(
                "o_loot_norrheim_milk_empty",
                "event_inherited();\r\ninv_object = o_inv_norrheim_milk_empty;",
                EventType.Create,
                0
            );

            // norrheim_milk::water loot Create
            Msl.AddNewEvent(
                "o_loot_norrheim_milk_water",
                "event_inherited();\r\ninv_object = o_inv_norrheim_milk_water;",
                EventType.Create,
                0
            );

            // ============================================================
            // 3. TABLE_EFFECTS
            // Названия баффа, положительного отклика и описания.
            // Статы в buff_desc не дублируем: игра сама покажет other.data.
            // ============================================================

            string tableEffects = Msl.GetStringGMLFromFile("gml_GlobalScript_table_effects");

            const string norrheimMilkBuffNameEnd =
                "\";buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;\"";

            const string norrheimMilkBuffDescEnd =
                "\";buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;\"";

            string LocalizedRow(string id, string ru, string en)
            {
                return "\"" + id + ";" + ru + ";"
                    + en + ";" + en + ";" + en + ";" + en + ";"
                    + en + ";" + en + ";" + en + ";" + en + ";"
                    + en + ";" + en + ";" + en + ";\", ";
            }

            string norrheimMilkBuffName = LocalizedRow(
                "o_b_drug_norrheim_milk",
                "Норрхеймское молоко",
                "Norrheim Milk"
            );

            string norrheimMilkAftereffectName = LocalizedRow(
                "o_b_drug_norrheim_milk_aftereffect",
                "Благотворный отклик",
                "Beneficial Aftereffect"
            );

            string norrheimMilkBuffDesc = LocalizedRow(
                "o_b_drug_norrheim_milk",
                "Восполняет ~lg~2%~/~ запаса здоровья каждый ход. После завершения оставляет ~lg~Благотворный отклик~/~.",
                "Replenishes ~lg~2%~/~ Max Health each turn. Leaves a beneficial ~lg~Aftereffect~/~ when it ends."
            );

            string norrheimMilkAftereffectDesc = LocalizedRow(
                "o_b_drug_norrheim_milk_aftereffect",
                "Длительное восстановительное действие старой алхимии.",
                "A long-lasting restorative effect of old-school alchemy."
            );

            if (!tableEffects.Contains(norrheimMilkBuffNameEnd))
                throw new Exception("Cursed Stimulants: buffNameEnd marker not found in table_effects");

            if (!tableEffects.Contains(norrheimMilkBuffDescEnd))
                throw new Exception("Cursed Stimulants: buffDescEnd marker not found in table_effects");

            tableEffects = tableEffects.Replace(
                norrheimMilkBuffNameEnd,
                norrheimMilkBuffName + norrheimMilkAftereffectName + norrheimMilkBuffNameEnd
            );

            tableEffects = tableEffects.Replace(
                norrheimMilkBuffDescEnd,
                norrheimMilkBuffDesc + norrheimMilkAftereffectDesc + norrheimMilkBuffDescEnd
            );

            Msl.SetStringGMLInFile(tableEffects, "gml_GlobalScript_table_effects");

            // ============================================================
            // 4. TABLE_ITEMS
            // Название предмета, механическое описание и lore.
            // Внутри текстов НЕ использовать ;
            // ============================================================

            string tableItems = Msl.GetStringGMLFromFile("gml_GlobalScript_table_items");

            const string norrheimMilkConsumNameEnd =
                "\";consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;\"";

            const string norrheimMilkConsumMidEnd =
                "\";consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;\"";

            const string norrheimMilkConsumDescEnd =
                "\";consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;\"";

            string norrheimMilkConsumName = LocalizedRow(
                "norrheim_milk",
                "Норрхеймское молоко",
                "Norrheim Milk"
            );

            string norrheimMilkConsumMid = LocalizedRow(
                "norrheim_milk",
                "Даёт эффект ~lg~Норрхеймского молока~/~ на ~y~33~/~ хода:##~lg~+33%~/~ к эффективности лечения#~lg~-4%~/~ к получаемому урону#Восполняет ~lg~2%~/~ запаса здоровья##После завершения оставляет ~lg~Благотворный отклик~/~ на ~y~2100~/~ ходов:##~lg~+10~/~ к макс. здоровью#~lg~+8%~/~ к регенерации здоровья#~lg~+10%~/~ к эффективности лечения#~lg~+2%~/~ к похищению жизни",
                "Grants the ~lg~Norrheim Milk~/~ effect for ~y~33~/~ turns:##~lg~+33%~/~ Healing Efficiency#~lg~-4%~/~ Damage Received#Replenishes ~lg~2%~/~ Max Health##When it ends, leaves a beneficial ~lg~Aftereffect~/~ for ~y~2100~/~ turns:##~lg~+10~/~ Max Health#~lg~+8%~/~ Health Restoration#~lg~+10%~/~ Healing Efficiency#~lg~+2%~/~ Life Drain"
            );

            string norrheimMilkConsumDesc = LocalizedRow(
                "norrheim_milk",
                "Норрхеймское молоко: молочно-жёлтый настой, доказывающий, что даже в суровых горах Фьялла, среди нужды, междоусобиц и грубого ремесла, старые мастера умели творить чудеса. Это апофеоз алхимии старой школы: опыт десятков поколений, где заведомо полезные для живой плоти ингредиенты не ломают тело, а усиливают друг друга. Кланы Норрхейм и Хальвейг до сих пор спорят, кто первым сварил его, поэтому настой также известен как Хальвейгская сыворотка.",
                "Norrheim Milk is a milky-yellow infusion proving that even in the harsh mountains of Fjall, amid hardship, feuds, and crude craft, the old masters could still work wonders. It is the apex of old-school alchemy: the experience of generations, where ingredients known to aid living flesh are made to strengthen one another instead of breaking the body. The clans of Norrheim and Halveig still argue over who brewed it first, which is why the draught is also known as Halveig Serum."
            );

            if (!tableItems.Contains(norrheimMilkConsumNameEnd))
                throw new Exception("Cursed Stimulants: consumNameEnd marker not found in table_items");

            if (!tableItems.Contains(norrheimMilkConsumMidEnd))
                throw new Exception("Cursed Stimulants: consumMidEnd marker not found in table_items");

            if (!tableItems.Contains(norrheimMilkConsumDescEnd))
                throw new Exception("Cursed Stimulants: consumDescEnd marker not found in table_items");

            tableItems = tableItems.Replace(
                norrheimMilkConsumNameEnd,
                norrheimMilkConsumName + norrheimMilkConsumNameEnd
            );

            tableItems = tableItems.Replace(
                norrheimMilkConsumMidEnd,
                norrheimMilkConsumMid + norrheimMilkConsumMidEnd
            );

            tableItems = tableItems.Replace(
                norrheimMilkConsumDescEnd,
                norrheimMilkConsumDesc + norrheimMilkConsumDescEnd
            );

            Msl.SetStringGMLInFile(tableItems, "gml_GlobalScript_table_items");

            // ============================================================
            // 5. TRADER
            // Пока добавляем алхимику напрямую.
            // Для релиза можно заменить на вариант с шансом.
            // ============================================================

            // Brynn alchemist - rare general access
            Msl.LoadGML("gml_Object_o_npc_alchemist_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 15)\r\n    ds_list_add(selling_loot_object, o_inv_norrheim_milk, 1);")
                .Save();

            // Brynn Fjall merchant - specialized access
            Msl.LoadGML("gml_Object_o_npc_merchant_fjall_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 30)\r\n    ds_list_add(selling_loot_object, o_inv_norrheim_milk, 1);")
                .Save();

            // Criminal syndicate drug dealer - better black market access
            Msl.LoadGML("gml_Object_o_npc_drugdealer_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 25)\r\n    ds_list_add(selling_loot_object, o_inv_norrheim_milk, 1);")
                .Save();
        }

        private void PatchSemigradWax()
        {
            // ============================================================
            // SEMIGRAD WAX / СЕМИГРАДСКИЙ ВОСК
            // ============================================================

            const int SEMIGRAD_WAX_BUFF_DURATION = 240;
            const int SEMIGRAD_WAX_AFTERMATH_DURATION = 120;

            // ============================================================
            // 1. OBJECTS
            // ============================================================

            // semigrad_wax::inv
            Msl.AddObject(
                name: "o_inv_semigrad_wax",
                spriteName: "s_inv_semigrad_wax",
                parentName: "o_inv_consum",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // semigrad_wax::loot
            Msl.AddObject(
                name: "o_loot_semigrad_wax",
                spriteName: "s_loot_semigrad_wax",
                parentName: "o_consument_loot",
                isVisible: true,
                isPersistent: false,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // semigrad_wax::buff
            Msl.AddObject(
                name: "o_b_drug_semigrad_wax",
                spriteName: "s_b_drug_semigrad_wax",
                parentName: "o_b_drugs",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            var semigradWaxBuffSprite = Msl.GetSprite("s_b_drug_semigrad_wax");
            semigradWaxBuffSprite.OriginX = 13;
            semigradWaxBuffSprite.OriginY = 13;

            // semigrad_wax::debuff / aftermath
            Msl.AddObject(
                name: "o_db_drug_semigrad_wax",
                spriteName: "s_db_drug_semigrad_wax",
                parentName: "o_db_drugs",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            var semigradWaxDebuffSprite = Msl.GetSprite("s_db_drug_semigrad_wax");
            semigradWaxDebuffSprite.OriginX = 13;
            semigradWaxDebuffSprite.OriginY = 13;

            // ============================================================
            // 2. EVENTS
            // ============================================================

            // semigrad_wax::inv Create
            Msl.AddNewEvent(
                "o_inv_semigrad_wax",
                "event_inherited();\r\nscr_consum_atr(\"semigrad_wax\");\r\ndrop_gui_sound = snd_drop_Ring_Light_Metal;\r\npickup_sound = snd_pick_Ring_Light_Gem;",
                EventType.Create,
                0
            );

            // semigrad_wax::inv Other 24
            Msl.AddNewEvent(
                "o_inv_semigrad_wax",
                "event_inherited();\r\nscr_effect_create(o_b_drug_semigrad_wax, " + SEMIGRAD_WAX_BUFF_DURATION + ");\r\naudio_play_sound(snd_healing_salve, 3, 0);\r\nscr_random_speech(\"useDrug\");",
                EventType.Other,
                24
            );

            // semigrad_wax::loot Create
            Msl.AddNewEvent(
                "o_loot_semigrad_wax",
                "event_inherited();\r\ninv_object = o_inv_semigrad_wax;\r\nnumber = 0;",
                EventType.Create,
                0
            );

            // semigrad_wax::buff Create
            Msl.AddNewEvent(
                "o_b_drug_semigrad_wax",
                "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();",
                EventType.Create,
                0
            );

            // semigrad_wax::buff Alarm 2
            Msl.AddNewEvent(
                "o_b_drug_semigrad_wax",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    __dsDebuggerMapClear(other.data);\r\n\r\n    ds_map_add(other.data, \"Mainhand_Efficiency\", 12);\r\n    ds_map_add(other.data, \"Offhand_Efficiency\", 12);\r\n    ds_map_add(other.data, \"Bodypart_Damage\", 15);\r\n    ds_map_add(other.data, \"Hit_Chance\", 4);\r\n    ds_map_add(other.data, \"FMB\", -5);\r\n}",
                EventType.Alarm,
                2
            );

            // semigrad_wax::buff Destroy
            Msl.AddNewEvent(
                "o_b_drug_semigrad_wax",
                "event_inherited();\r\n\r\nif (duration <= 0)\r\n    scr_effect_create(o_db_drug_semigrad_wax, " + SEMIGRAD_WAX_AFTERMATH_DURATION + ", target, target);",
                EventType.Destroy,
                0
            );

            // semigrad_wax::debuff Create
            Msl.AddNewEvent(
                "o_db_drug_semigrad_wax",
                "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();",
                EventType.Create,
                0
            );

            // semigrad_wax::debuff Alarm 2
            // По образцу отходняков здесь НЕ делаем __dsDebuggerMapClear(other.data).
            Msl.AddNewEvent(
                "o_db_drug_semigrad_wax",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    ds_map_add(other.data, \"Mainhand_Efficiency\", -20);\r\n    ds_map_add(other.data, \"Offhand_Efficiency\", -20);\r\n    ds_map_add(other.data, \"Hit_Chance\", -5);\r\n    ds_map_add(other.data, \"Bodypart_Damage\", -10);\r\n    ds_map_add(other.data, \"FMB\", 12);\r\n    ds_map_add(other.data, \"Pain_Change\", 1);\r\n    ds_map_add(other.data, \"Sanity_Change\", -0.15);\r\n    ds_map_add(other.data, \"Morale_Change\", -0.2);\r\n}",
                EventType.Alarm,
                2
            );

            // ============================================================
            // 3. TABLE_EFFECTS
            // ============================================================

            string tableEffects = Msl.GetStringGMLFromFile("gml_GlobalScript_table_effects");

            const string semigradWaxBuffNameEnd =
                "\";buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;\"";

            const string semigradWaxBuffDescEnd =
                "\";buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;\"";

            string LocalizedRow(string id, string ru, string en)
            {
                return "\"" + id + ";" + ru + ";"
                    + en + ";" + en + ";" + en + ";" + en + ";"
                    + en + ";" + en + ";" + en + ";" + en + ";"
                    + en + ";" + en + ";" + en + ";\", ";
            }

            string semigradWaxBuffName = LocalizedRow(
                "o_b_drug_semigrad_wax",
                "Семиградский воск",
                "Semigrad Wax"
            );

            string semigradWaxAftermathName = LocalizedRow(
                "o_db_drug_semigrad_wax",
                "Последствия Семиградского воска",
                "Semigrad Wax Aftermath"
            );

            string semigradWaxBuffDesc = LocalizedRow(
                "o_b_drug_semigrad_wax",
                "Приводит к ~r~последствиям~/~.",
                "Leads to unpleasant ~r~Aftermath~/~."
            );

            if (!tableEffects.Contains(semigradWaxBuffNameEnd))
                throw new Exception("Cursed Stimulants: buffNameEnd marker not found in table_effects");

            if (!tableEffects.Contains(semigradWaxBuffDescEnd))
                throw new Exception("Cursed Stimulants: buffDescEnd marker not found in table_effects");

            tableEffects = tableEffects.Replace(
                semigradWaxBuffNameEnd,
                semigradWaxBuffName + semigradWaxAftermathName + semigradWaxBuffNameEnd
            );

            tableEffects = tableEffects.Replace(
                semigradWaxBuffDescEnd,
                semigradWaxBuffDesc + semigradWaxBuffDescEnd
            );

            Msl.SetStringGMLInFile(tableEffects, "gml_GlobalScript_table_effects");

            // ============================================================
            // 4. TABLE_ITEMS
            // ============================================================

            string tableItems = Msl.GetStringGMLFromFile("gml_GlobalScript_table_items");

            const string semigradWaxConsumNameEnd =
                "\";consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;\"";

            const string semigradWaxConsumMidEnd =
                "\";consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;\"";

            const string semigradWaxConsumDescEnd =
                "\";consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;\"";

            string semigradWaxConsumName = LocalizedRow(
                "semigrad_wax",
                "Семиградский воск",
                "Semigrad Wax"
            );

            string semigradWaxConsumMid = LocalizedRow(
                "semigrad_wax",
                "Даёт эффект ~lg~Семиградского воска~/~ на ~y~240~/~ ходов:##~lg~+12%~/~ к эффективности обеих рук#~lg~+15%~/~ к травмирующему урону#~lg~+4%~/~ к точности#~lg~-5%~/~ к шансу неудачи##Употребление чревато ~r~последствиями~/~.",
                "Grants the ~lg~Semigrad Wax~/~ effect for ~y~240~/~ turns:##~lg~+12%~/~ Hands Efficiency#~lg~+15%~/~ Bodypart Damage#~lg~+4%~/~ Accuracy#~lg~-5%~/~ Fumble Chance##Using it leads to unpleasant ~r~Aftermath~/~."
            );

            string semigradWaxConsumDesc = LocalizedRow(
                "semigrad_wax",
                "Семиградский воск: густая рыже-жёлтая боевая мазь из Скадии, излюбленное средство княжеских дружинников. Перед схваткой её втирают в ладони, пальцы и запястья: смесь воска, смолы и жгучих северных трав разгоняет кровь в руках, делает хват твёрже, а движения - увереннее и злее. В Земле Семи Городов знают: победа достигается любой ценой, и этот воск лишь честно следует тому же правилу. Сначала его жар ведёт руку, но затем разгорается всё сильнее, проваливается в жилы и кости, оставляя руки гореть так, будто их было бы милосерднее отсечь.",
                "Semigrad Wax is a thick reddish-yellow battle ointment from Skadia, favored by the knyaz's druzhina. Before a fight, it is rubbed into the palms, fingers, and wrists: a mixture of wax, resin, and burning northern herbs drives blood into the hands, making the grip firmer and every movement surer and meaner. In the Land of Seven Cities, they know that victory is won at any cost, and this wax merely follows the same rule honestly. At first its heat guides the hand, but then it burns ever hotter, sinking into veins and bones, leaving the hands aflame as if cutting them off would be the kinder mercy."
            );

            if (!tableItems.Contains(semigradWaxConsumNameEnd))
                throw new Exception("Cursed Stimulants: consumNameEnd marker not found in table_items");

            if (!tableItems.Contains(semigradWaxConsumMidEnd))
                throw new Exception("Cursed Stimulants: consumMidEnd marker not found in table_items");

            if (!tableItems.Contains(semigradWaxConsumDescEnd))
                throw new Exception("Cursed Stimulants: consumDescEnd marker not found in table_items");

            tableItems = tableItems.Replace(
                semigradWaxConsumNameEnd,
                semigradWaxConsumName + semigradWaxConsumNameEnd
            );

            tableItems = tableItems.Replace(
                semigradWaxConsumMidEnd,
                semigradWaxConsumMid + semigradWaxConsumMidEnd
            );

            tableItems = tableItems.Replace(
                semigradWaxConsumDescEnd,
                semigradWaxConsumDesc + semigradWaxConsumDescEnd
            );

            Msl.SetStringGMLInFile(tableItems, "gml_GlobalScript_table_items");

            // ============================================================
            // 5. TRADER
            // ============================================================

            // Brynn alchemist - rare general access
            Msl.LoadGML("gml_Object_o_npc_alchemist_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 15)\r\n    ds_list_add(selling_loot_object, o_inv_semigrad_wax, 1);")
                .Save();

            // Brynn Skadian merchant - specialized access
            Msl.LoadGML("gml_Object_o_npc_merchant_skadia_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 35)\r\n    ds_list_add(selling_loot_object, o_inv_semigrad_wax, 1);")
                .Save();

            // Criminal syndicate drug dealer - better black market access
            Msl.LoadGML("gml_Object_o_npc_drugdealer_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 25)\r\n    ds_list_add(selling_loot_object, o_inv_semigrad_wax, 1);")
                .Save();
        }

        private void PatchAxonianGran()
        {
            // ============================================================
            // AXONIAN GRAN / АКСОНСКАЯ ГРАНЬ
            // ============================================================

            const int AXONIAN_GRAN_BUFF_DURATION = 240;
            const int AXONIAN_GRAN_AFTERMATH_DURATION = 120;

            // ============================================================
            // 1. OBJECTS
            // ============================================================

            // axonian_gran::inv
            Msl.AddObject(
                name: "o_inv_axonian_gran",
                spriteName: "s_inv_axonian_gran",
                parentName: "o_inv_consum",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // axonian_gran::loot
            Msl.AddObject(
                name: "o_loot_axonian_gran",
                spriteName: "s_loot_axonian_gran",
                parentName: "o_consument_loot",
                isVisible: true,
                isPersistent: false,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            // axonian_gran::buff
            Msl.AddObject(
                name: "o_b_drug_axonian_gran",
                spriteName: "s_b_drug_axonian_gran",
                parentName: "o_b_drugs",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            var axonianGranBuffSprite = Msl.GetSprite("s_b_drug_axonian_gran");
            axonianGranBuffSprite.OriginX = 13;
            axonianGranBuffSprite.OriginY = 13;

            // axonian_gran::debuff / aftermath
            Msl.AddObject(
                name: "o_db_drug_axonian_gran",
                spriteName: "s_db_drug_axonian_gran",
                parentName: "o_db_drugs",
                isVisible: true,
                isPersistent: true,
                isAwake: true,
                collisionShapeFlags: CollisionShapeFlags.Circle
            );

            var axonianGranDebuffSprite = Msl.GetSprite("s_db_drug_axonian_gran");
            axonianGranDebuffSprite.OriginX = 13;
            axonianGranDebuffSprite.OriginY = 13;

            // ============================================================
            // 2. EVENTS
            // ============================================================

            // axonian_gran::inv Create
            Msl.AddNewEvent(
                "o_inv_axonian_gran",
                "event_inherited();\r\nscr_consum_atr(\"axonian_gran\");\r\ndrop_gui_sound = snd_item_gem_drop;\r\npickup_sound = snd_item_gem_pick;",
                EventType.Create,
                0
            );

            // axonian_gran::inv Other 24
            Msl.AddNewEvent(
                "o_inv_axonian_gran",
                "event_inherited();\r\nscr_effect_create(o_b_drug_axonian_gran, " + AXONIAN_GRAN_BUFF_DURATION + ");\r\nscr_random_speech(\"useDrug\");",
                EventType.Other,
                24
            );

            // axonian_gran::loot Create
            Msl.AddNewEvent(
                "o_loot_axonian_gran",
                "event_inherited();\r\ninv_object = o_inv_axonian_gran;\r\nnumber = 0;",
                EventType.Create,
                0
            );

            // axonian_gran::buff Create
            Msl.AddNewEvent(
                "o_b_drug_axonian_gran",
                "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();",
                EventType.Create,
                0
            );

            // axonian_gran::buff Alarm 2
            Msl.AddNewEvent(
                "o_b_drug_axonian_gran",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    __dsDebuggerMapClear(other.data);\r\n\r\n    ds_map_add(other.data, \"PRR\", 10);\r\n    ds_map_add(other.data, \"Block_Power\", 10);\r\n    ds_map_add(other.data, \"Block_Recovery\", 10);\r\n    ds_map_add(other.data, \"Damage_Returned\", 20);\r\n}",
                EventType.Alarm,
                2
            );

            // axonian_gran::buff Other 10
            // Улучшает состояние всех частей тела на 0.33% каждый ход, по образцу Spleenwort.
            Msl.AddNewEvent(
                "o_b_drug_axonian_gran",
                "event_inherited();\r\n\r\nwith (target)\r\n    scr_bodyPartsConditionChange(id, 0.33);",
                EventType.Other,
                10
            );

            // axonian_gran::buff Destroy
            Msl.AddNewEvent(
                "o_b_drug_axonian_gran",
                "event_inherited();\r\n\r\nif (duration <= 0)\r\n    scr_effect_create(o_db_drug_axonian_gran, " + AXONIAN_GRAN_AFTERMATH_DURATION + ", target, target);",
                EventType.Destroy,
                0
            );

            // axonian_gran::debuff Create
            Msl.AddNewEvent(
                "o_db_drug_axonian_gran",
                "event_inherited();\r\nstack = 1;\r\nscr_buff_atr();",
                EventType.Create,
                0
            );

            // axonian_gran::debuff Alarm 2
            // По образцу отходняков здесь НЕ делаем __dsDebuggerMapClear(other.data).
            Msl.AddNewEvent(
                "o_db_drug_axonian_gran",
                "event_inherited();\r\n\r\nwith (target)\r\n{\r\n    ds_map_add(other.data, \"Hunger_Change\", 1.5);\r\n    ds_map_add(other.data, \"Thirst_Change\", 2);\r\n    ds_map_add(other.data, \"Fatigue_Change\", 0.2);\r\n    ds_map_add(other.data, \"MP_Restoration\", -20);\r\n}",
                EventType.Alarm,
                2
            );

            // ============================================================
            // 3. TABLE_EFFECTS
            // ============================================================

            string tableEffects = Msl.GetStringGMLFromFile("gml_GlobalScript_table_effects");

            const string axonianGranBuffNameEnd =
                "\";buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;buff_name_end;\"";

            const string axonianGranBuffDescEnd =
                "\";buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;buff_desc_end;\"";

            string LocalizedRow(string id, string ru, string en)
            {
                return "\"" + id + ";" + ru + ";"
                    + en + ";" + en + ";" + en + ";" + en + ";"
                    + en + ";" + en + ";" + en + ";" + en + ";"
                    + en + ";" + en + ";" + en + ";\", ";
            }

            string axonianGranBuffName = LocalizedRow(
                "o_b_drug_axonian_gran",
                "Аксонская грань",
                "Axonian Gran"
            );

            string axonianGranAftermathName = LocalizedRow(
                "o_db_drug_axonian_gran",
                "Последствия Аксонской грани",
                "Axonian Gran Aftermath"
            );

            string axonianGranBuffDesc = LocalizedRow(
                "o_b_drug_axonian_gran",
                "Улучшает состояние всех частей тела на ~lg~0.33%~/~ каждый ход.##Приводит к ~r~последствиям~/~.",
                "Improves the Condition of all body parts by ~lg~0.33%~/~ each turn.##Leads to unpleasant ~r~Aftermath~/~."
            );

            if (!tableEffects.Contains(axonianGranBuffNameEnd))
                throw new Exception("Cursed Stimulants: buffNameEnd marker not found in table_effects");

            if (!tableEffects.Contains(axonianGranBuffDescEnd))
                throw new Exception("Cursed Stimulants: buffDescEnd marker not found in table_effects");

            tableEffects = tableEffects.Replace(
                axonianGranBuffNameEnd,
                axonianGranBuffName + axonianGranAftermathName + axonianGranBuffNameEnd
            );

            tableEffects = tableEffects.Replace(
                axonianGranBuffDescEnd,
                axonianGranBuffDesc + axonianGranBuffDescEnd
            );

            Msl.SetStringGMLInFile(tableEffects, "gml_GlobalScript_table_effects");

            // ============================================================
            // 4. TABLE_ITEMS
            // ============================================================

            string tableItems = Msl.GetStringGMLFromFile("gml_GlobalScript_table_items");

            const string axonianGranConsumNameEnd =
                "\";consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;consum_name_end;\"";

            const string axonianGranConsumMidEnd =
                "\";consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;consum_mid_end;\"";

            const string axonianGranConsumDescEnd =
                "\";consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;consum_desc_end;\"";

            string axonianGranConsumName = LocalizedRow(
                "axonian_gran",
                "Аксонская грань",
                "Axonian Gran"
            );

            string axonianGranConsumMid = LocalizedRow(
                "axonian_gran",
                "Даёт эффект ~lg~Аксонской грани~/~ на ~y~240~/~ ходов:##~lg~+10%~/~ к шансу блока#~lg~+10~/~ к силе блока#~lg~+10%~/~ к восст. силы блока#~lg~+20%~/~ к отражению урона#Улучшает состояние всех частей тела на ~lg~0.33%~/~ каждый ход##Употребление чревато ~r~последствиями~/~.",
                "Grants the ~lg~Axonian Gran~/~ effect for ~y~240~/~ turns:##~lg~+10%~/~ Block Chance#~lg~+10~/~ Block Power#~lg~+10%~/~ Block Power Recovery#~lg~+20%~/~ Damage Reflection#Improves the Condition of all body parts by ~lg~0.33%~/~ each turn##Using it leads to unpleasant ~r~Aftermath~/~."
            );

            string axonianGranConsumDesc = LocalizedRow(
                "axonian_gran",
                "Подъязычный целительный кристалл из Нистры, созданный как ответ грубым настоям, мазям и порошкам прочих земель. Нистрийские учёные считают такой способ приёма прорывом алхимии и медицины: вещество растворяется под языком быстро, чисто и без потери силы. Каждая грань содержит филигранно выверенную дозу, рассчитанную по старым аксонским трактатам, где даже форма служит мере, а мера - дисциплине. Для Деспотата каждая такая грань - малый, но безупречный довод в пользу его права называться истинным наследником Аксонской империи.",
                "A sublingual healing crystal from Nistra, created as an answer to the crude infusions, ointments, and powders of other lands. Nistrian scholars consider this method of administration a breakthrough in alchemy and medicine: the substance dissolves under the tongue quickly, cleanly, and without loss of potency. Each gran contains a filigree-precise dose calculated according to old Axonian treatises, where even form serves measure, and measure serves discipline. For the Despotate, each such gran is a small but flawless argument for its right to be called the true heir of the Axonian Empire."
            );

            if (!tableItems.Contains(axonianGranConsumNameEnd))
                throw new Exception("Cursed Stimulants: consumNameEnd marker not found in table_items");

            if (!tableItems.Contains(axonianGranConsumMidEnd))
                throw new Exception("Cursed Stimulants: consumMidEnd marker not found in table_items");

            if (!tableItems.Contains(axonianGranConsumDescEnd))
                throw new Exception("Cursed Stimulants: consumDescEnd marker not found in table_items");

            tableItems = tableItems.Replace(
                axonianGranConsumNameEnd,
                axonianGranConsumName + axonianGranConsumNameEnd
            );

            tableItems = tableItems.Replace(
                axonianGranConsumMidEnd,
                axonianGranConsumMid + axonianGranConsumMidEnd
            );

            tableItems = tableItems.Replace(
                axonianGranConsumDescEnd,
                axonianGranConsumDesc + axonianGranConsumDescEnd
            );

            Msl.SetStringGMLInFile(tableItems, "gml_GlobalScript_table_items");

            // ============================================================
            // 5. TRADER
            // ============================================================

            // Brynn alchemist - rare general access
            Msl.LoadGML("gml_Object_o_npc_alchemist_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 15)\r\n    ds_list_add(selling_loot_object, o_inv_axonian_gran, 1);")
                .Save();

            // Brynn Nistrian merchant - specialized access
            Msl.LoadGML("gml_Object_o_npc_merchant_nistra_brynn_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 35)\r\n    ds_list_add(selling_loot_object, o_inv_axonian_gran, 1);")
                .Save();

            // Criminal syndicate drug dealer - better black market access
            Msl.LoadGML("gml_Object_o_npc_drugdealer_Other_19")
                .MatchAll()
                .InsertBelow("if (irandom(99) < 25)\r\n    ds_list_add(selling_loot_object, o_inv_axonian_gran, 1);")
                .Save();
        }

        private void PatchLeifCaravanStock()
        {
            // ============================================================
            // LEIF CARAVAN STOCK / ЛЕЙФ - РЕДКИЕ СТИМУЛЯТОРЫ КАРАВАНА
            // ============================================================
            //
            // Вставляем перед scr_caravanFollowerEventLeifGiftTradeCheck(true, false),
            // потому что этот вызов выглядит как финальная проверка/обработка торговли.
            //
            // Не вызываем scr_selling_loot_object второй раз.
            // Просто добавляем предметы в selling_loot_object через ds_list_add.
            //
            // Лояльность >= 50:
            //     15% шанс получить 1 предмет из группы:
            //     Квиратх / Эвердра / Норрхеймское молоко
            //
            // Лояльность >= 75:
            //     15% шанс получить 1 предмет из группы:
            //     Семиградский воск / Аксонская грань
            //
            // При 75+ лояльности оба блока независимы,
            // поэтому Лейф может получить 0, 1 или 2 новых предмета.

            // Важно:
            // Other_19 Лейфа часто меняется другими модами.
            // Поэтому не используем MatchFrom по длинному блоку ассортимента.
            //
            // Также не ищем точную строку:
            //     scr_caravanFollowerEventLeifGiftTradeCheck(true, false);
            //
            // В зависимости от декомпиляции/патча она может выглядеть как:
            //     scr_caravanFollowerEventLeifGiftTradeCheck(1, 0);
            //     scr_caravanFollowerEventLeifGiftTradeCheck(true,false);
            //
            // Поэтому ищем только имя функции:
            //     scr_caravanFollowerEventLeifGiftTradeCheck
            //
            // и вставляем наш блок прямо перед строкой с этим вызовом.
            //
            // Не вызываем scr_selling_loot_object второй раз.
            // Просто добавляем предметы в selling_loot_object через ds_list_add.

            string leifEvent = Msl.GetStringGMLFromFile("gml_Object_o_npc_leif_caravan_Other_19");

            const string leifFinalCheckFunction =
                "scr_caravanFollowerEventLeifGiftTradeCheck";

            const string cursedStimulantsLeifStock =
                "// Cursed Stimulants - Leif special stock\r\n" +
                "if (scr_caravanFollowerLoyaltyGet(object_get_name(object_index)) >= 50)\r\n" +
                "{\r\n" +
                "    if (irandom(99) < 15)\r\n" +
                "        ds_list_add(selling_loot_object, choose(o_inv_kvirath, o_inv_everdra, o_inv_norrheim_milk), 1);\r\n" +
                "}\r\n\r\n" +
                "if (scr_caravanFollowerLoyaltyGet(object_get_name(object_index)) >= 75)\r\n" +
                "{\r\n" +
                "    if (irandom(99) < 15)\r\n" +
                "        ds_list_add(selling_loot_object, choose(o_inv_semigrad_wax, o_inv_axonian_gran), 1);\r\n" +
                "}\r\n\r\n";

            if (leifEvent.Contains("Cursed Stimulants - Leif special stock"))
                return;

            int markerIndex = leifEvent.IndexOf(leifFinalCheckFunction);

            if (markerIndex < 0)
                throw new Exception("Cursed Stimulants: Leif final trade check function not found");

            int insertIndex = leifEvent.LastIndexOf('\n', markerIndex);

            if (insertIndex < 0)
                insertIndex = markerIndex;
            else
                insertIndex += 1;

            leifEvent = leifEvent.Insert(insertIndex, cursedStimulantsLeifStock);

            Msl.SetStringGMLInFile(leifEvent, "gml_Object_o_npc_leif_caravan_Other_19");
        }

        private void PatchSpriteOrigins()
        {
            // ============================================================
            // LOOT SPRITE ORIGINS / СПРАЙТЫ ПРЕДМЕТОВ НА ЗЕМЛЕ
            // ============================================================

            var everdraLoot = Msl.GetSprite("s_loot_everdra");
            everdraLoot.OriginX = 11;
            everdraLoot.OriginY = 11;

            var kvirathLoot = Msl.GetSprite("s_loot_kvirath");
            kvirathLoot.OriginX = 11;
            kvirathLoot.OriginY = 11;

            var norrheimMilkLoot = Msl.GetSprite("s_loot_norrheim_milk");
            norrheimMilkLoot.OriginX = 11;
            norrheimMilkLoot.OriginY = 11;

            var norrheimMilkEmptyLoot = Msl.GetSprite("s_loot_norrheim_milk_empty");
            norrheimMilkEmptyLoot.OriginX = 11;
            norrheimMilkEmptyLoot.OriginY = 11;

            var norrheimMilkWaterLoot = Msl.GetSprite("s_loot_norrheim_milk_water");
            norrheimMilkWaterLoot.OriginX = 11;
            norrheimMilkWaterLoot.OriginY = 11;

            var semigradWaxLoot = Msl.GetSprite("s_loot_semigrad_wax");
            semigradWaxLoot.OriginX = 11;
            semigradWaxLoot.OriginY = 11;

            var axonianGranLoot = Msl.GetSprite("s_loot_axonian_gran");
            axonianGranLoot.OriginX = 11;
            axonianGranLoot.OriginY = 11;
        }
    }
}
