//*****************************************************************************
//** 3541. Find Most Frequent Vowel and Consonant                  leetcode  **
//*****************************************************************************
//** In strings where letters sing their song,                               **
//** We count which vowel comes out strong.                                  **
//** Then consonants compete in kind,                                        **
//** Their sums reveal the score we find.                                    **
//*****************************************************************************

int maxFreqSum(char* s) {
    int len = strlen(s);
    int maxVowel = 0;
    int maxCon = 0;
    int letter[132] = {0};
    for(int i = 0; i < len; i++)
    {
        int hashbrown = s[i];
//        printf("%d  \n",hashbrown);
        letter[hashbrown]++;
        if((hashbrown == 97)||(hashbrown == 101)||(hashbrown == 105)||(hashbrown == 111)||(hashbrown == 117))
        {
            if(letter[hashbrown] > maxVowel) maxVowel = letter[hashbrown];
        }
        else
            if(letter[hashbrown] > maxCon) maxCon = letter[hashbrown];
            
    }
    return maxVowel + maxCon;
}