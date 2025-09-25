//*****************************************************************************
//** 120. Triangle                                                 leetcode  **
//*****************************************************************************
//** A triangle of numbers, paths intertwined,                               **
//** Choose care with each step, not just what you find.                     **
//** From bottom to top, the answers will flow,                              **
//** The minimum sum is the way you must go.                                 **
//*****************************************************************************

int minimumTotal(int** triangle, int triangleSize, int* triangleColSize) {
//************************************************************************
//** This code did not work :(                                          **
//************************************************************************
/*
    int path = 0;
    for(int i = 0; i < triangleSize; i++)
    {
        int min = INT_MAX;
        for(int j = 0; j < triangleColSize[i]; j++)
        {
            if(min > triangle[i][j]) {
                min = triangle[i][j];
            }
        }
        printf("%d \n",min);
        path += min;
    }
    return path;
}
*/
    int dp[triangleColSize[triangleSize - 1]];
    for(int i = 0; i < triangleColSize[triangleSize - 1]; i++) {
        dp[i] = triangle[triangleSize - 1][i];
    }

    for(int i = triangleSize - 2; i >= 0; i--) {
        for(int j = 0; j < triangleColSize[i]; j++) {
            dp[j] = triangle[i][j] + (dp[j] < dp[j+1] ? dp[j] : dp[j+1]);
        }
    }

    return dp[0];
}