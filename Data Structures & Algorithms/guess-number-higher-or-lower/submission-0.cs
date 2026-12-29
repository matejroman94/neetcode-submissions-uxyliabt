/** 
 * Forward declaration of guess API.
 * @param  num   your guess
 * @return 	     -1 if num is higher than the picked number
 *			      1 if num is lower than the picked number
 *               otherwise return 0
 * int guess(int num);
 */

public class Solution : GuessGame {

    private int _guessNumber;

    public int GuessNumber(int n) {
        _guessNumber = n;

        int high = int.MaxValue;
        int low = 0;
        int num = ((high - low) / 2) + low;
        int res = guess(num);
        while(res != 0)
        {
            if(res == 1)
            {
                low = num + 1;
                num = ((high - low) / 2) + low;
            }
            else{
                high = num -1;
                num = ((high - low) / 2) + low;
            }
            res = guess(num);
        }
        return num;
    }
}