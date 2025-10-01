// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        // 1. 宣告整數變數
        int age = 20;
        Console.WriteLine($"1. int age = {age}");

        // 2. 宣告浮點數變數
        float pi = 3.14f;
        Console.WriteLine($"2. float pi = {pi}");

        // 3. 宣告雙精度浮點數
        double price = 99.99;
        Console.WriteLine($"3. double price = {price}");

        // 4. 宣告字元變數
        char grade = 'A';
        Console.WriteLine($"4. char grade = {grade}");

        // 5. 宣告布林變數
        bool isPassed = true;
        Console.WriteLine($"5. bool isPassed = {isPassed}");

        // 6. 宣告字串變數
        string name = "Alice";
        Console.WriteLine($"6. string name = {name}");

        // 7. 常數宣告
        const double TAX = 0.05;
        Console.WriteLine($"7. const double TAX = {TAX}");

        // 8. 隱含型別宣告（var）
        var score = 100;
        Console.WriteLine($"8. var score = {score}");

        // 9. 整數型別：byte
        byte b = 255;
        Console.WriteLine($"9. byte b = {b}");

        // 10. 整數型別：short
        short s = -32768;
        Console.WriteLine($"10. short s = {s}");

        // 11. 整數型別：long
        long l = 1234567890123;
        Console.WriteLine($"11. long l = {l}");

        // 12. 無號整數：uint
        uint u = 123u;
        Console.WriteLine($"12. uint u = {u}");

        // 13. 無號整數：ulong
        ulong ul = 1234567890123456789;
        Console.WriteLine($"13. ulong ul = {ul}");

        // 14. 十六進位表示法
        int hex = 0xFF;
        Console.WriteLine($"14. int hex = {hex}");

        // 15. 二進位表示法
        int bin = 0b1010;
        Console.WriteLine($"15. int bin = {bin}");

        // 16. 科學記號表示法
        double exp = 1.2e3;
        Console.WriteLine($"16. double exp = {exp}");

        // 17. 字串插值
        int x = 5;
        Console.WriteLine($"17. 字串插值: x = {x}");

        // 18. 字串連接
        string a = "Hello";
        string bb = "World";
        Console.WriteLine($"18. 字串連接: {a + " " + bb}");

        // 19. 字串長度
        string str = "abc";
        Console.WriteLine($"19. 字串長度: {str.Length}");

        // 20. 字串轉整數
        string s20 = "123";
        int i20 = int.Parse(s20);
        Console.WriteLine($"20. 字串轉整數: {i20}");

        // 21. 整數轉字串
        int n21 = 456;
        string sn21 = n21.ToString();
        Console.WriteLine($"21. 整數轉字串: {sn21}");

        // 22. 布林運算
        bool a22 = true, b22 = false;
        Console.WriteLine($"22. 布林運算: {a22 && b22}");

        // 23. 比較運算
        int a23 = 10, b23 = 20;
        Console.WriteLine($"23. 比較運算: {a23 < b23}");

        // 24. 自動型別推斷
        var flag24 = false;
        Console.WriteLine($"24. 自動型別推斷: {flag24.GetType()}");

        // 25. Nullable 型別
        int? n25 = null;
        Console.WriteLine($"25. Nullable 型別: {n25.HasValue}");

        // 26. 型別轉換（顯式）
        double d26 = 9.8;
        int i26 = (int)d26;
        Console.WriteLine($"26. 型別轉換（顯式）: {i26}");

        // 27. 型別轉換（Convert 類別）
        string s27 = "789";
        int i27 = Convert.ToInt32(s27);
        Console.WriteLine($"27. 型別轉換（Convert 類別）: {i27}");

        // 28. 取得型別名稱
        int a28 = 1;
        Console.WriteLine($"28. 取得型別名稱: {a28.GetType().Name}");

        // 29. 宣告多個變數
        int x29 = 1, y29 = 2, z29 = 3;
        Console.WriteLine($"29. 宣告多個變數: {x29 + y29 + z29}");

        // 30. 宣告陣列
        int[] arr30 = {1, 2, 3};
        Console.WriteLine($"30. 宣告陣列: {arr30[0]}");

        // 31. 字串分割
        string s31 = "a,b,c";
        string[] parts31 = s31.Split(',');
        Console.WriteLine($"31. 字串分割: {parts31[1]}");

        // 32. 字串轉大寫
        string s32 = "abc";
        Console.WriteLine($"32. 字串轉大寫: {s32.ToUpper()}");

        // 33. 字串轉小寫
        string s33 = "ABC";
        Console.WriteLine($"33. 字串轉小寫: {s33.ToLower()}");

        // 34. 字串去除空白
        string s34 = "  hello  ";
        Console.WriteLine($"34. 字串去除空白: {s34.Trim()}");

        // 35. 字串包含判斷
        string s35 = "hello";
        Console.WriteLine($"35. 字串包含判斷: {s35.Contains("ll")}");

        // 36. 字串取子字串
        string s36 = "abcdef";
        Console.WriteLine($"36. 字串取子字串: {s36.Substring(2, 3)}");

        // 37. 字串替換
        string s37 = "apple";
        Console.WriteLine($"37. 字串替換: {s37.Replace("a", "A")}");

        // 38. 字串格式化
        string s38 = string.Format("{0} + {1} = {2}", 1, 2, 3);
        Console.WriteLine($"38. 字串格式化: {s38}");

        // 39. 字串轉字元陣列
        string s39 = "abc";
        char[] chars39 = s39.ToCharArray();
        Console.WriteLine($"39. 字串轉字元陣列: {chars39[1]}");

        // 40. 字元判斷
        char c40 = '9';
        Console.WriteLine($"40. 字元判斷: {char.IsDigit(c40)}");

        // 41. 字元轉整數
        char c41 = '7';
        int i41 = c41 - '0';
        Console.WriteLine($"41. 字元轉整數: {i41}");

        // 42. 宣告 decimal 型別
        decimal money42 = 100.5m;
        Console.WriteLine($"42. decimal money = {money42}");

        // 43. 宣告 object 型別
        object o43 = "test";
        Console.WriteLine($"43. object o = {o43}");

        // 44. 宣告 dynamic 型別
        dynamic d44 = 123;
        Console.WriteLine($"44. dynamic d = {d44}");

        // 45. 型別安全檢查（is）
        object o45 = "abc";
        Console.WriteLine($"45. 型別安全檢查: {o45 is string}");

        // 46. 型別轉換（as）
        object o46 = "abc";
        string s46 = o46 as string;
        Console.WriteLine($"46. 型別轉換（as）: {s46}");

        // 47. 預設值 default
        int i47 = default;
        Console.WriteLine($"47. 預設值 default: {i47}");

        // 48. 最大/最小值
        Console.WriteLine($"48. int.MaxValue = {int.MaxValue}, int.MinValue = {int.MinValue}");

        // 49. 資料型別範圍查詢
        Console.WriteLine($"49. byte.MinValue ~ byte.MaxValue: {byte.MinValue} ~ {byte.MaxValue}");

        // 50. 變數命名規則
        int studentScore50 = 90;
        Console.WriteLine($"50. 變數命名規則: studentScore = {studentScore50}");
    }
}
