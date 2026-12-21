using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        Task1(3);

        Task2();

        Console.WriteLine(Task3(new long[] { 1, 2, 1, 3, 2, 4 }));

        Console.WriteLine(Task4(4, new int[0][]));
        Console.WriteLine(Task4(4, new int[][] { new int[] { 1, 2 } }));

        Task5();

        Console.WriteLine(Task6(new long[] { 3, 10, 5, 25, 2, 8 }));
    }

    static void Task1(int n)
    {
        Generate1(0, 0, n, new StringBuilder());
    }

    static void Generate1(int open, int close, int n, StringBuilder sb)
    {
        if (sb.Length == 2 * n)
        {
            Console.WriteLine(sb.ToString());
            return;
        }

        if (open < n)
        {
            sb.Append('(');
            Generate1(open + 1, close, n, sb);
            sb.Length--;
        }

        if (close < open)
        {
            sb.Append(')');
            Generate1(open, close + 1, n, sb);
            sb.Length--;
        }
    }

    static void Task2()
    {
        PrefixTrie trie = new PrefixTrie();

        string[] ops =
        {
            "ADD apple",
            "ADD app",
            "COUNT ap",
            "REMOVE app",
            "COUNT ap",
            "COUNT apple",
            "ADD application",
            "COUNT app"
        };

        foreach (string op in ops)
        {
            string[] parts = op.Split(' ');

            if (parts[0] == "ADD")
            {
                trie.Add(parts[1]);
            }
            else if (parts[0] == "REMOVE")
            {
                trie.Remove(parts[1]);
            }
            else
            {
                Console.WriteLine(trie.Count(parts[1]));
            }
        }
    }

    static string Task3(long[] nums)
    {
        long xor = 0;

        foreach (long x in nums)
        {
            xor ^= x;
        }

        long diffBit = xor & -xor;
        long a = 0;
        long b = 0;

        foreach (long x in nums)
        {
            if ((x & diffBit) == 0)
            {
                a ^= x;
            }
            else
            {
                b ^= x;
            }
        }

        if (a > b)
        {
            long t = a;
            a = b;
            b = t;
        }

        return a + " " + b;
    }

    static long Task4(int n, int[][] forbidden)
    {
        int[] block = new int[n];

        foreach (int[] f in forbidden)
        {
            block[f[0] - 1] |= 1 << (f[1] - 1);
        }

        int all = (1 << n) - 1;

        return Dfs4(0, n, all, block, 0, 0, 0);
    }

    static long Dfs4(int row, int n, int all, int[] block, int cols, int d1, int d2)
    {
        if (row == n)
        {
            return 1;
        }

        int avail = all & ~(cols | d1 | d2) & ~block[row];
        long res = 0;

        while (avail != 0)
        {
            int bit = avail & -avail;
            avail -= bit;

            res += Dfs4(
                row + 1,
                n,
                all,
                block,
                cols | bit,
                ((d1 | bit) << 1) & all,
                (d2 | bit) >> 1
            );
        }

        return res;
    }

    static void Task5()
    {
        WordTrieKth trie = new WordTrieKth();

        string[] ops =
        {
            "ADD apple",
            "ADD app",
            "ADD application",
            "ADD apt",
            "KTH ap 2",
            "KTH ap 4",
            "KTH ap 5",
            "REMOVE app",
            "KTH ap 2",
            "KTH a 1",
            "KTH z 1"
        };

        foreach (string op in ops)
        {
            string[] parts = op.Split(' ');

            if (parts[0] == "ADD")
            {
                trie.Add(parts[1]);
            }
            else if (parts[0] == "REMOVE")
            {
                trie.Remove(parts[1]);
            }
            else
            {
                string ans = trie.Kth(parts[1], int.Parse(parts[2]));
                Console.WriteLine(ans == null ? "NONE" : ans);
            }
        }
    }

    static long Task6(long[] nums)
    {
        XorTrie trie = new XorTrie();
        trie.Insert(0);

        long prefix = 0;
        long ans = 0;

        foreach (long x in nums)
        {
            prefix ^= x;

            long cur = trie.MaxXor(prefix);
            if (cur > ans)
            {
                ans = cur;
            }

            trie.Insert(prefix);
        }

        return ans;
    }
}

class TrieNode2
{
    public TrieNode2[] next = new TrieNode2[26];
    public int count;
}

class PrefixTrie
{
    TrieNode2 root = new TrieNode2();

    public void Add(string s)
    {
        root.count++;
        TrieNode2 cur = root;

        foreach (char ch in s)
        {
            int idx = ch - 'a';

            if (cur.next[idx] == null)
            {
                cur.next[idx] = new TrieNode2();
            }

            cur = cur.next[idx];
            cur.count++;
        }
    }

    public void Remove(string s)
    {
        root.count--;
        TrieNode2 cur = root;

        foreach (char ch in s)
        {
            int idx = ch - 'a';
            cur = cur.next[idx];
            cur.count--;
        }
    }

    public int Count(string prefix)
    {
        TrieNode2 cur = root;

        foreach (char ch in prefix)
        {
            int idx = ch - 'a';

            if (cur.next[idx] == null)
            {
                return 0;
            }

            cur = cur.next[idx];
        }

        return cur.count;
    }
}

class Node5
{
    public Node5[] next = new Node5[26];
    public bool end;
    public int size;
}

class WordTrieKth
{
    Node5 root = new Node5();

    public void Add(string s)
    {
        root.size++;
        Node5 cur = root;

        foreach (char ch in s)
        {
            int idx = ch - 'a';

            if (cur.next[idx] == null)
            {
                cur.next[idx] = new Node5();
            }

            cur = cur.next[idx];
            cur.size++;
        }

        cur.end = true;
    }

    public void Remove(string s)
    {
        root.size--;
        Node5 cur = root;

        foreach (char ch in s)
        {
            int idx = ch - 'a';
            cur = cur.next[idx];
            cur.size--;
        }

        cur.end = false;
    }

    public string Kth(string prefix, int k)
    {
        Node5 cur = root;

        foreach (char ch in prefix)
        {
            int idx = ch - 'a';

            if (cur.next[idx] == null)
            {
                return null;
            }

            cur = cur.next[idx];
        }

        if (cur.size < k)
        {
            return null;
        }

        StringBuilder sb = new StringBuilder(prefix);

        while (true)
        {
            if (cur.end)
            {
                if (k == 1)
                {
                    return sb.ToString();
                }

                k--;
            }

            bool moved = false;

            for (int i = 0; i < 26; i++)
            {
                Node5 child = cur.next[i];

                if (child == null)
                {
                    continue;
                }

                if (k <= child.size)
                {
                    sb.Append((char)('a' + i));
                    cur = child;
                    moved = true;
                    break;
                }

                k -= child.size;
            }

            if (!moved)
            {
                return null;
            }
        }
    }
}

class XorNode
{
    public XorNode[] next = new XorNode[2];
}

class XorTrie
{
    XorNode root = new XorNode();

    public void Insert(long x)
    {
        XorNode cur = root;

        for (int bit = 29; bit >= 0; bit--)
        {
            int b = (int)((x >> bit) & 1);

            if (cur.next[b] == null)
            {
                cur.next[b] = new XorNode();
            }

            cur = cur.next[b];
        }
    }

    public long MaxXor(long x)
    {
        XorNode cur = root;
        long res = 0;

        for (int bit = 29; bit >= 0; bit--)
        {
            int b = (int)((x >> bit) & 1);
            int want = 1 - b;

            if (cur.next[want] != null)
            {
                res |= 1L << bit;
                cur = cur.next[want];
            }
            else
            {
                cur = cur.next[b];
            }
        }

        return res;
    }
}