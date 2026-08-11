// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr= new int[n];
// int max=-999;
// for (int i = 0; i < n; i++)
// {
//     arr[i]=Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//     if (arr[i] > max)
//     {
//         max=arr[i];
//     }
// }
// Console.Write(max);


//Task2
// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr= new int[n];
// int cnt=0;
// for (int i = 0; i < n; i++)
// {
//     arr[i]=Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//       for (int j = 0; j < n; j++)
//       {
//         if (arr[i] == arr[j])
//         {
//             cnt++;
//         }
//       }
// }
// if (cnt > 1)
// {
//     Console.Write("Yes");
// }


//Task3
// string n= Console.ReadLine();
// int cnt=0;
//     if(n =='a'){
//         cnt++;
//     }

// Console.WriteLine("Vowels:" + cnt);


//Task5
// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr= new int[n];
// int max=-999;
// for (int i = 0; i < n; i++)
// {
//     arr[i]=Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//     if(arr[i]>max)
//     {
//         max=arr[i];
//     }
// }
// Console.WriteLine(max);

//Task6
// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr= new int[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i]=Convert.ToInt32(Console.ReadLine());
// }
// for(int i=n-1; i >= 0; i--)
// {
//     Console.Write(arr[i-1]);
//       break;
// }

//Task7
// Console.Write("a =");
// int a=Convert.ToInt32(Console.ReadLine());
// Console.Write("b = ");
// int b=Convert.ToInt32(Console.ReadLine());


// Console.WriteLine("quotient = " + a/b);
// Console.WriteLine("remainder = " + a%b);

//Task9
int n=Convert.ToInt32(Console.ReadLine());
int[] arr= new int[n];
int sum=0,cnt=0;
for (int i = 0; i < n; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < n; i++)
{
    sum+=arr[i];
    cnt++;
}
Console.WriteLine(sum/cnt);
//Task10
// void Sum(int n)
// {
//     for (int i = 1; i <= n; i++)
//     {
//         for (int j = 1; j < i; j++)
//         {
//             Console.Write(j+" ");
//         }
//         Console.WriteLine(i+" ");
//     }
// }
// int n=Convert.ToInt32(Console.ReadLine());
// Sum(n);



