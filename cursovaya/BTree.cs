using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace cursovaya
{
    internal class BTree
    {
        public int t;
        public NodeBtree root;
        public int? foundKey;
        public BTree(int rank)
        {
            t = rank;
            root = new NodeBtree(true);
        }
        public void Insert(int key)
        {
            NodeBtree r = root;
            if (r.keys.Count == 2 * t - 1)
            {
                NodeBtree s = new NodeBtree(false);
                root = s;
                s.children.Add(r);
                SplitChild(s, 0, r);
                InsertNonFull(s, key);
            }
            else
                InsertNonFull(r, key);
        }
        private void InsertNonFull(NodeBtree node, int key)
        {
            int i = node.keys.Count - 1;
            if(node.isLeaf)
            {
                node.keys.Add(0);
                while(i>=0 && key < node.keys[i])
                {
                    node.keys[i + 1] = node.keys[i];
                    i--;
                }
                node.keys[i + 1] = key;
            }
            else
            {
                while (i >= 0 && key < node.keys[i])
                    i--;
                i++;
                if (node.children[i].keys.Count == 2*t-1)
                {
                    SplitChild(node, i, node.children[i]);
                    if (key > node.keys[i])
                        i++;
                }
                InsertNonFull(node.children[i], key);
            }
        }
        private void SplitChild(NodeBtree x, int i, NodeBtree y)
        {
            NodeBtree z = new NodeBtree(y.isLeaf);
            int middleKey = y.keys[t - 1];
            for (int j = 0; j < t - 1; j++)
                z.keys.Add(y.keys[j + t]);
            if (!y.isLeaf)
            {
                for (int j = 0; j < t; j++)
                    z.children.Add(y.children[j + t]);
            }
            y.keys.RemoveRange(t - 1, y.keys.Count - (t - 1));
            if (!y.isLeaf)
                y.children.RemoveRange(t, y.children.Count - t);
            x.children.Insert(i + 1, z);
            x.keys.Insert(i, middleKey);
        }
        public bool Search(int key)
        {
            return SearchNode(root, key);
        }
        private bool SearchNode(NodeBtree node, int key)
        {
            int i = 0;
            while (i < node.keys.Count && key > node.keys[i])
                i++;
            if (i < node.keys.Count && key == node.keys[i])
            {
                foundKey = key;
                return true;
            }
            if (node.isLeaf)
                return false;
            return SearchNode(node.children[i], key);
        }
        public void Delete(int k)
        {
            if (root == null || root.keys.Count == 0) return;
            DeleteInternal(root, k);
            if (!root.isLeaf && root.keys.Count == 0)
                root = root.children[0];
        }
        private void DeleteInternal(NodeBtree x, int k)
        {
            int idx = LowerBound(x.keys, k);
            if (idx < x.keys.Count && x.keys[idx] == k)
            {
                if (x.isLeaf)
                {
                    x.keys.RemoveAt(idx);
                    return;
                }
                else
                {
                    NodeBtree y = x.children[idx];
                    NodeBtree z = x.children[idx + 1];
                    if (y.keys.Count >= t)
                    {
                        int pred = GetPredecessor(y);
                        x.keys[idx] = pred;
                        DeleteInternal(y, pred);
                        return;
                    }
                    if (z.keys.Count >= t)
                    {
                        int succ = GetSuccessor(z);
                        x.keys[idx] = succ;
                        DeleteInternal(z, succ);
                        return;
                    }
                    MergeChildren(x, idx);
                    if (x == root && x.keys.Count == 0)
                        root = x.children[0];
                    DeleteInternal(x.children[idx], k);
                    return;
                }
            }
            if (x.isLeaf)
                return;
            int i = idx;
            if (x.children[i].keys.Count == t - 1)
                FillChild(x, i);
            if (i > x.keys.Count) i = x.keys.Count;
            if (i >= x.children.Count)
                i = x.children.Count - 1;
            DeleteInternal(x.children[i], k);
            if (x == root && !x.isLeaf && x.keys.Count == 0)
                root = x.children[0];
        }
        private int LowerBound(List<int> a, int k)
        {
            int l = 0, r = a.Count;
            while (l < r)
            {
                int m = (l + r) >> 1;
                if (a[m] < k) l = m + 1; else r = m;
            }
            return l;
        }
        private int GetPredecessor(NodeBtree node)
        {
            NodeBtree cur = node;
            while (!cur.isLeaf)
                cur = cur.children[cur.children.Count - 1];
            return cur.keys[cur.keys.Count - 1];
        }
        private int GetSuccessor(NodeBtree node)
        {
            NodeBtree cur = node;
            while (!cur.isLeaf)
                cur = cur.children[0];
            return cur.keys[0];
        }
        private void MergeChildren(NodeBtree x, int i)
        {
            NodeBtree y = x.children[i];
            NodeBtree z = x.children[i + 1];
            y.keys.Add(x.keys[i]);
            y.keys.AddRange(z.keys);
            if (!z.isLeaf)
                y.children.AddRange(z.children);
            x.keys.RemoveAt(i);
            x.children.RemoveAt(i + 1);
        }
        private void FillChild(NodeBtree x, int i)
        {
            NodeBtree child = x.children[i];
            if (i - 1 >= 0 && x.children[i - 1].keys.Count >= t)
                BorrowFromPrev(x, i);
            else if (i + 1 < x.children.Count && x.children[i + 1].keys.Count >= t)
                BorrowFromNext(x, i);
            else
            {
                if (i + 1 < x.children.Count)
                    MergeChildren(x, i);
                else
                    MergeChildren(x, i - 1);
            }
        }
        private void BorrowFromPrev(NodeBtree x, int i)
        {
            NodeBtree child = x.children[i];
            NodeBtree left = x.children[i - 1];
            child.keys.Insert(0, x.keys[i - 1]);
            if (!child.isLeaf)
                child.children.Insert(0, left.children[left.children.Count - 1]);
            x.keys[i - 1] = left.keys[left.keys.Count - 1];
            left.keys.RemoveAt(left.keys.Count - 1);
            if (!left.isLeaf)
                left.children.RemoveAt(left.children.Count - 1);
        }
        private void BorrowFromNext(NodeBtree x, int i)
        {
            NodeBtree child = x.children[i];
            NodeBtree right = x.children[i + 1];
            child.keys.Add(x.keys[i]);
            if (!child.isLeaf)
                child.children.Add(right.children[0]);
            x.keys[i] = right.keys[0];
            right.keys.RemoveAt(0);
            if (!right.isLeaf)
                right.children.RemoveAt(0);
        }
        public void Draw(Graphics g, float centerX, int startY)
        {
            if (root == null) return;
            DrawNode(g, root, centerX, startY);
        }
        public int GetTreeHeight(NodeBtree node)
        {
            if (node == null)
                return 0;
            if (node.isLeaf)
                return 1;
            int maxChildHeight = 0;
            foreach (var child in node.children)
                maxChildHeight = Math.Max(maxChildHeight, GetTreeHeight(child));
            return maxChildHeight + 1;
        }
        public float MeasureWidth(NodeBtree node)
        {
            if (node.isLeaf)
            {
                using (Font font = new Font("Times New Roman", 11, FontStyle.Bold))
                {
                    string text = string.Join(" | ", node.keys);
                    return Math.Max(60, text.Length * 12);
                }
            }
            float total = 0;
            foreach (var child in node.children)
                total += MeasureWidth(child) + 35;
            return Math.Max(total, 60);
        }
        private float DrawNode(Graphics g, NodeBtree node, float x, float y)
        {
            const int verticalSpacing = 90;
            const int keyHeight = 34;
            const int childSpacing = 30;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            using (Pen thickPen = new Pen(Color.Black, 2f))
            using (Font font = new Font("Times New Roman", 11, FontStyle.Bold))
            {
                string text = string.Join(" | ", node.keys);
                SizeF size = g.MeasureString(text, font);
                float nodeWidth = Math.Max(50, size.Width + 25);
                float startX = x - nodeWidth / 2;
                RectangleF rect = new RectangleF(startX, y, nodeWidth, keyHeight);
                DrawSingleRectNode(g, node, rect.X, rect.Y, rect.Width, rect.Height);
                if (node.isLeaf)
                    return nodeWidth;
                List<float> childCenters = new List<float>();
                float totalWidth = 0;
                for (int i = 0; i < node.children.Count; i++)
                {
                    float childWidth = MeasureWidth(node.children[i]);
                    float childX = x - MeasureWidth(node) / 2 + totalWidth + childWidth / 2;
                    childCenters.Add(childX);
                    totalWidth += childWidth + childSpacing;
                }
                float parentCenterX = rect.X + rect.Width / 2;
                float parentBottomY = rect.Bottom;
                for (int i = 0; i < childCenters.Count; i++)
                {
                    float childY = y + verticalSpacing;
                    float childTopY = childY;
                    g.DrawLine(thickPen, parentCenterX, parentBottomY, childCenters[i], childTopY);
                    DrawNode(g, node.children[i], childCenters[i], childY);
                }
                return totalWidth;
            }
        }
        private void DrawSingleRectNode(Graphics g, NodeBtree node, float x, float y, float width, float height)
        {
            RectangleF rect = new RectangleF(x, y, width, height);
            using (Brush brush = new SolidBrush(Color.FromArgb(235, 235, 235)))
                g.FillRectangle(brush, rect);
            using (Pen thickBorder = new Pen(Color.Black, 2f))
                g.DrawRectangle(thickBorder, rect.X, rect.Y, rect.Width, rect.Height);
            using (Font font = new Font("Times New Roman", 11, FontStyle.Bold))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                string text = string.Join(" | ", node.keys);
                string[] parts = text.Split('|');
                SizeF totalSize = g.MeasureString(text, font);
                float textX = rect.X + (width - totalSize.Width) / 2;
                float textY = rect.Y + (height - totalSize.Height) / 2 - 1;
                float currentX = textX;
                foreach (string part in parts)
                {
                    string trimmed = part.Trim();
                    SizeF partSize = g.MeasureString(trimmed, font);
                    if (int.TryParse(trimmed, out int val) && val == foundKey)
                        using (Brush glow = new SolidBrush(Color.FromArgb(200, 207, 33, 33)))
                            g.FillRectangle(glow, currentX - 2, textY - 1, partSize.Width + 4, partSize.Height + 2);
                    g.DrawString(trimmed, font, Brushes.Black, currentX, textY);
                    currentX += partSize.Width;
                    if (part != parts.Last())
                    {
                        SizeF barSize = g.MeasureString("|", font);
                        g.DrawString("|", font, Brushes.Black, currentX, textY);
                        currentX += barSize.Width + 3;
                    }
                }
            }
        }
    }
}