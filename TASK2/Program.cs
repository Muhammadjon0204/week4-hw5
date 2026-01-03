
using System.Runtime.CompilerServices;

System.Console.WriteLine("Enter the words!!");
int cnt=0;
while (true)
{
string s=Console.ReadLine();
    if (s == "end")
    {
        System.Console.WriteLine(cnt);
        return;
    }
    cnt++;
}

