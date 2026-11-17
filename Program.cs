//Console.WriteLine("Hello, World!");


#region Repeat
////salam


//string Repeat(string text,int count=1)
//{
//    string res = " ";
//    for(int i = 0; i < count; i++)
//    {
//        res += text;
//    }
//    return res;
//}

//Console.WriteLine(Repeat("salam "));

//#endregion

//#region stringde tekrar karakterlerin yoxlanilmasi 

//string text = "Azerbaycan";
// foreach(int c in char)
//{
//    Console.WriteLine(text);

//}
#endregion

//string text = "Azerbaycan";
//void RemoveChar(string a)
//{
//    string res = "";
//    foreach(char c in a)
//    {

//    }
//}

//#endregion

//string a(string a)
//{
//    //Console.WriteLine("salam");
//    return a;
//}

//Console.WriteLine(a("salam"));

//string text = "salam";
//Console.WriteLine(text.Substring(0,4));



//int[] num = new int [1];
//num[0] = 3;
//Console.WriteLine(num[0]);

///////////////////evde praktika 11.16



//string email = "abdsema@gmail.com";
//Console.WriteLine(email.Contains("@"));

//Console.WriteLine("ad ve soyadi daxil edin: ");

//string name =  Console.ReadLine();
//string[] arr = name.Split(',');
//foreach (string item in arr)
//{
//    Console.Write(item);
//}

//int[] numb = { 1, 31, 123, 4, 32 };


//Array.Sort(numb);
//Console.WriteLine(string.Join(",",numb));
//Console.WriteLine(name.Replace('a','e'));

#region 1
//Console.WriteLine("Emailinizi daxil edin: ");
//string mail = Console.ReadLine();

//Console.WriteLine(
//mail.Contains('@') && mail.EndsWith(".com") ? "dogrudur" : "yansidir"
//);
#endregion

#region 2
//string ChangeValue(string sentences, string old, string newValue)
//{
//    return sentences.Replace(old, newValue);
//}

//Console.WriteLine(ChangeValue("Hello, Dunya", "Dunya", "World!"));
#endregion

#region 3

//Console.WriteLine("Ad ve soyadinizi daxil edin: ");

//string CreateUserName(string surname, string name)
//{
//    return surname.Substring(0,3) +" "+ name.Substring(0,3);
//}

//Console.WriteLine(CreateUserName("Abdullazada", "Sama"));

#endregion

#region 4

//int[] arr = { 12, 31, 43, 63, 6, 3, 134, 53, 12, 31, 31 };

//for(int i = 0; i < arr.Length; i++)
//{
//    int count = 0;

//    for(int j=0;j< arr.Length; j++)
//    {
//        count++;
//    }

//    if(count >1 && Array.IndexOf(arr, arr[i]) == i){
//        Console.WriteLine(arr[i]);
//    }
//}

#endregion


#region 5

//int[] arr = { 5, -3, 8, -1, 12, -7 };


//for(int i = 0; i < arr.Length; i++)
//{
//    if (arr[i] < 0)
//    {
//        arr[i] = 0;
//    }
//}

//foreach(int i in arr) {
//    Console.Write(i);
//}
#endregion

#region 6 

//Console.WriteLine("Metn daxil edin: ");
//string name = Console.ReadLine();
//string reverse = new string (name.Reverse().ToArray());


//Console.WriteLine(name == reverse? "metn polindromdur": "metn polindrom deyil");

#endregion

#region 7

//int[] arr1 = { 2, 4, 6, 8 };
//int[] arr2 = { 2, 4, 6, 8 };
//Console.WriteLine(arr1.SequenceEqual(arr2));

#endregion

#region 8
int[] arr = {-4, 8, -2, 15, 0, -7, 3};
int[] musbet = new int[arr.Length];
int[] menfi = new int[arr.Length];

int m = 0;
int n = 0;
for (int i = 0; i < arr.Length; i++)
{
    if (arr[i] > 0)
    {
        musbet[m] = arr[i];
        m++;
    }
    else if(arr[i] < 0)
    {
        menfi[n] = arr[i];
        n++;
    }
}
    Console.WriteLine(string.Join(", ", musbet.Take(m)));
    Console.WriteLine(string.Join(", ", menfi.Take(n)));


#endregion