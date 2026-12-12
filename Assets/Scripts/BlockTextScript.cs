using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockTextScript : MonoBehaviour
{
    private string block1_1_1 = "My name is Cornelia.";
    private string block1_1_2 = "I have been hosting";
    private string block1_1_3 = "this speed dating event";
    private string block1_1_4 = "every year for three years!";
    private string block1_1_5 = "Do you like the venue?";
    private string[] round1_1 = new string[5];
    private string[] round1_2 = new string[5];
    private string[] round1_3 = new string[5];
    private string[][] npc1 = new string[3][];
    public string[][][] answer = new string[3][][];

    private void Awake()
    {
        round1_1[0] = block1_1_1;
        round1_1[1] = block1_1_2;
        round1_1[2] = block1_1_3;
        round1_1[3] = block1_1_4;
        round1_1[4] = block1_1_5;
        npc1[0] = round1_1;
        answer[0] = npc1;
    }
}
