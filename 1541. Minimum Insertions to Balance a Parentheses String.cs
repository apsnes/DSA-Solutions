// Stack - Naive
public class Solution
{
    public int MinInsertions(string s)
    {
        var stack = new Stack<char>();
        var res = 0;
        var i = 0;
        while (i < s.Length - 1)
        {
            if (s[i] == '(') stack.Push('(');
            if (s[i] == ')' && s[i + 1] == ')')
            {
                if (stack.Count == 0) res++;
                else stack.Pop();
                i += 2;
                continue;
            }
            else if (s[i] == ')') 
            {
                res++;
                if (stack.Count > 0) stack.Pop();
                else res++;
            }
            i++;
        }
        if (i == s.Length - 1)
        {
            if (s[i] == '(') stack.Push('(');
            else if (s[i] == ')' && stack.Count == 0) res += 2;
            else
            {
                res++;
                stack.Pop();
            };
        }

        res += stack.Count() * 2;

        return res;
    }
}

// Counting values rather than relying on stack
public class Solution
{
    public int MinInsertions(string s)
    {
        var res = 0;
        var i = 0;
        var leftCount = 0;

        while (i < s.Length)
        {
            if (s[i] == '(') leftCount++;
            if (s[i] == ')' && i + 1 < s.Length && s[i + 1] == ')')
            {
                i += 2;
                if (leftCount > 0) leftCount--;
                else res++;
                continue;
            }
            else if (s[i] == ')')
            {
                if (leftCount > 0) leftCount--;
                else res++;
                res++;
            }
            i++;
        }
        
        res += leftCount * 2;
        return res;
    }
}
