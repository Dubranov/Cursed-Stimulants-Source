function scr_cursed_stimulants_textloader()
{
    array_push(
        global.consum_csv,
        scr_cs_table_row_generator(
            global.consum_csv,
            "id", "everdra",
            "Price", "240",
            "Cat", "drug",
            "Subcat", "",
            "Material", "organic",
            "Weight", "Very Light",
            "Thirsty", "8",
            "Intoxication", "8",
            "tags", "common"
        )
    );

   array_push(
        global.consum_csv,
        scr_cs_table_row_generator(
            global.consum_csv,
            "id", "kvirath",
            "Price", "320",
            "Cat", "drug",
            "Subcat", "",
            "Material", "organic",
            "Weight", "Light",
            "Thirsty", "14",
            "Intoxication", "33",
            "Duration", "44",
            "Toxicity_Change", "1",
            "MoraleSituational", "-4",
            "tags", "common"
        )
    );

    array_push(
        global.consum_csv,
        scr_cs_table_row_generator(
            global.consum_csv,
            "id", "norrheim_milk",
            "Price", "410",
            "Cat", "drug",
            "Subcat", "",
            "Material", "glass",
            "Weight", "Medium",
            "Duration", "20",
            "Thirsty", "-5",
            "Hunger_Change", "-0.5",
            "Immunity_Change", "0.2",
            "Pain_Change", "-0.5",
            "max_hp_res", "10",
	    "HP_Turn", "2",
            "bottle", "1",
            "tags", "rare"
        )
    );

    array_push(
        global.consum_csv,
        scr_cs_table_row_generator(
            global.consum_csv,
            "id", "semigrad_wax",
            "Price", "270",
            "Cat", "drug",
            "Subcat", "",
            "Material", "metal",
            "Weight", "Light",
            "Immunity", "7",
            "Pain", "12",
            "MoraleSituational", "10",
            "Fatigue", "-4",
            "Duration", "20",
            "Pain_Change", "0.5",
            "tags", "uncommon"
        )
    );

    array_push(
        global.consum_csv,
        scr_cs_table_row_generator(
            global.consum_csv,
            "id", "axonian_gran",
            "Price", "240",
            "Cat", "drug",
            "Subcat", "",
            "Material", "glass",
            "Weight", "Very Light",
            "MoraleSituational", "5",
            "SanitySituational", "8",
            "MoraleDiet", "4",
            "Fatigue", "-4",
            "Thirsty", "8",
            "Duration", "40",
            "Healing_Received", "25",
            "tags", "uncommon"
        )
    );

    scr_array2d_to_map(
        global.consum_csv,
        global.consum_stat_data,
        global.consum_string_attribute
    );
}
