using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestSubArray : MonoBehaviour {
    int[] arrA = { -1, 2, 3, -6, 5, 6, 7};
    int[] arrB = { -3, -2, -3, -6, -5, -6, -7 };
	
    int maxSub(int[] arr){
        if (arr == null || arr.Length == 0)
            return int.MinValue;
        int max = arr[0];
        int maxStart = 0;
        int maxLen = 1;

        int currentStart = 0;

        for (int i = 0; i < arr.Length;i++){
            int temp = sumOfSub(arr, currentStart, i);

            if (temp > max)
            {
                max = temp;
            }

            if (temp<0){
                currentStart = i + 1;
                if (currentStart >= arr.Length)
                    return max;
                continue;
            }


            //else if (temp > 0){
            //    continue;
            //}
            //else{

            //}
        }

        return max;
    }

    int sumOfSub(int[] arr,int start,int end){
        int sum = 0;
        for (int i = start; i <= end;i++){
            sum += arr[i];
        }
        return sum;
    }

    void Start()
    {
        Debug.Log(maxSub(arrA));
        Debug.Log(maxSub(arrB));
    }
    // Update is called once per frame
    void Update () {
		
	}
}
