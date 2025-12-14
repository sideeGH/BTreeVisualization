using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cursovaya
{
    internal class NodeBtree
    {
        public List<int> keys;
        public List<NodeBtree> children;
        public bool isLeaf;
        public NodeBtree(bool leaf)
        {
            isLeaf = leaf;
            keys = new List<int>();
            children = new List<NodeBtree>();
        }
    }
}
