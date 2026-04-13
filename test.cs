using System;
public class Test {
    public static void Main() {
        var message = "ÒÎÂÀÐ";
        var m = message.ToLowerInvariant();
        Console.WriteLine(m.Contains("עמגאנ"));
        Console.WriteLine(m);
    }
}
