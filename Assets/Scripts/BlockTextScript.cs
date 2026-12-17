using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockTextScript : MonoBehaviour
{
    private string block1_1_1 = "my name is cornelia.";
    private string block1_1_2 = "i have been hosting";
    private string block1_1_3 = "this speed dating event";
    private string block1_1_4 = "every year for three years!";
    private string block1_1_5 = "do you like the venue?";

    private string block1_2_1 = "good to hear.";
    private string block1_2_2 = "my aunt owns this place,";
    private string block1_2_3 = "so she would be happy to";
    private string block1_2_4 = "hear that. so, are you single?";

    private string block1_3_1 = "what a perfect place for you to be at then!";
    private string block1_3_2 = "you're pretty good";
    private string block1_3_3 = "at this, i'm impressed.";
    private string block1_3_4 = "i think you are ready to go, last";
    private string block1_3_5 = "question... will you buy me a drink";
    private string block1_3_6 = "for being such a good host?";
    private string block1_3_7 = "(and date!)";

    private string block2_1_1 = "hi, i'm wenda. nice to meet";
    private string block2_1_2 = "you. sorry i am a bit flushed,";
    private string block2_1_3 = "i just ran here straight from";
    private string block2_1_4 = "work! so... do you have a job?";

    private string block2_2_1 = "nice. i'm working an internship";
    private string block2_2_2 = "right now. takes up a lot of my";
    private string block2_2_3 = "time but it's worth it.";
    private string block2_2_4 = "whenever i have time off i just";
    private string block2_2_5 = "chill with my cat, she's the";
    private string block2_2_6 = "best. do you like cats?";

    private string block2_3_1 = "gemini! yeah she's the best. we";
    private string block2_3_2 = "spend most our evenings watching";
    private string block2_3_3 = "late night tv, popcorn and hot whiskey";
    private string block2_3_4 = "calms me down after a long day.";
    private string block2_3_5 = "how do you spend your evenings?";

    private string block3_1_1 = "hi. my name is maurice. i study";
    private string block3_1_2 = "music, currently in a";
    private string block3_1_3 = "band. we play gigs now and";
    private string block3_1_4 = "then. are you into music?";

    private string block3_2_1 = "good. its a dealbreaker for";
    private string block3_2_2 = "me if not. my total passion is";
    private string block3_2_3 = "music, thats wy i moved here,";
    private string block3_2_4 = "the music scene is so diverse. do";
    private string block3_2_5 = "you have any hobbies or passions?";

    private string block3_3_1 = "cool, im not one to stay";
    private string block3_3_2 = "at home often, i try to spend my";
    private string block3_3_3 = "weekends going club to club.";
    private string block3_3_4 = "the nightlife here is pretty";
    private string block3_3_5 = "vibrant, i know some good spots";
    private string block3_3_6 = "too, i could show you if";
    private string block3_3_7 = "you're into that?";

    private string[] round1_1 = new string[5];
    private string[] round1_2 = new string[4];
    private string[] round1_3 = new string[7];

    private string[] round2_1 = new string[4];
    private string[] round2_2 = new string[6];
    private string[] round2_3 = new string[5];

    private string[] round3_1 = new string[4];
    private string[] round3_2 = new string[5];
    private string[] round3_3 = new string[7];

    private string[][] npc1 = new string[3][];
    private string[][] npc2 = new string[3][];
    private string[][] npc3 = new string[3][];
    public string[][][] answer = new string[3][][];

    private void Awake()
    {
        round1_1[0] = block1_1_1; //
        round1_1[1] = block1_1_2;
        round1_1[2] = block1_1_3;
        round1_1[3] = block1_1_4;
        round1_1[4] = block1_1_5;
        round1_2[0] = block1_2_1; //
        round1_2[1] = block1_2_2;
        round1_2[2] = block1_2_3;
        round1_2[3] = block1_2_4;
        round1_3[0] = block1_3_1; //
        round1_3[1] = block1_3_2;
        round1_3[2] = block1_3_3;
        round1_3[3] = block1_3_4;
        round1_3[4] = block1_3_5;
        round1_3[5] = block1_3_6;
        round1_3[6] = block1_3_7;

        round2_1[0] = block2_1_1; //
        round2_1[1] = block2_1_2;
        round2_1[2] = block2_1_3;
        round2_1[3] = block2_1_4;
        round2_2[0] = block2_2_1; //
        round2_2[1] = block2_2_2;
        round2_2[2] = block2_2_3;
        round2_2[3] = block2_2_4;
        round2_2[4] = block2_2_5;
        round2_2[5] = block2_2_6;
        round2_3[0] = block2_3_1; //
        round2_3[1] = block2_3_2;
        round2_3[2] = block2_3_3;
        round2_3[3] = block2_3_4;
        round2_3[4] = block2_3_5;

        round3_1[0] = block3_1_1; //
        round3_1[1] = block3_1_2;
        round3_1[2] = block3_1_3;
        round3_1[3] = block3_1_4;
        round3_2[0] = block3_2_1; //
        round3_2[1] = block3_2_2;
        round3_2[2] = block3_2_3;
        round3_2[3] = block3_2_4;
        round3_2[3] = block3_2_5;
        round3_3[0] = block3_3_1; //
        round3_3[1] = block3_3_2;
        round3_3[2] = block3_3_3;
        round3_3[3] = block3_3_4;
        round3_3[4] = block3_3_5;
        round3_3[5] = block3_3_6;
        round3_3[6] = block3_3_7;


        npc1[0] = round1_1;
        npc1[1] = round1_2;
        npc1[2] = round1_3;
        npc2[0] = round2_1;
        npc2[1] = round2_2;
        npc2[2] = round2_3;
        npc3[0] = round3_1;
        npc3[1] = round3_2;
        npc3[2] = round3_3;
        answer[0] = npc1;
        answer[1] = npc2;
        answer[2] = npc3;
    }
}
