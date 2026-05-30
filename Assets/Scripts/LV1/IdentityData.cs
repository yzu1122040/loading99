public static class IdentityData
{
    public static string finalName = "";
    public static string finalGender = "";
    public static string finalFamily = "";

    public static int finalFamilyType = 0;

    public static string finalSkill = "";
    public static int finalSkillType = 0;

    public static void SetGender(string gender)
    {
        finalGender = gender;
        UnityEngine.Debug.Log("IdentityData 存入性別：" + finalGender);
    }

    public static void SetFamily(string family)
    {
        finalFamily = family;

        if (family == "豪門家庭")
        {
            finalFamilyType = 1;
            finalSkill = "豪門技能";
            finalSkillType = 1;
        }
        else if (family == "菁英家庭")
        {
            finalFamilyType = 2;
            finalSkill = "菁英技能";
            finalSkillType = 2;
        }
        else if (family == "溫馨家庭")
        {
            finalFamilyType = 3;
            finalSkill = "溫馨技能";
            finalSkillType = 3;
        }

        UnityEngine.Debug.Log("IdentityData 存入家庭：" + finalFamily);
        UnityEngine.Debug.Log("IdentityData 存入技能：" + finalSkill);
    }
}