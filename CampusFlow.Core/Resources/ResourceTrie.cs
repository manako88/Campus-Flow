using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusFlow.Core.Resources;

public class ResourceTrie
{
    private class TrieNode
    {
        public Dictionary<char, TrieNode> Children { get; set; }
            = new Dictionary<char, TrieNode>();

        public List<Resource> Resources { get; set; }
            = new List<Resource>();
    }

    private readonly TrieNode root = new TrieNode();

    public void Insert(Resource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource));

        string name = resource.Name.Trim().ToLowerInvariant();

        TrieNode current = root;

        foreach (char character in name)
        {
            if (!current.Children.ContainsKey(character))
            {
                current.Children[character] = new TrieNode();
            }

            current = current.Children[character];
        }

        current.Resources.Add(resource);
    }

    public List<Resource> Search(string prefix)
    {
        List<Resource> results = new List<Resource>();

        if (string.IsNullOrWhiteSpace(prefix))
            return results;

        prefix = prefix.Trim().ToLowerInvariant();

        TrieNode current = root;

        foreach (char character in prefix)
        {
            if (!current.Children.ContainsKey(character))
                return results;

            current = current.Children[character];
        }

        CollectResources(current, results);

        return results;
    }

    // recusrion method to call its self until it reaches the ending nodes.
    private void CollectResources(TrieNode node, List<Resource> results)
    {
        results.AddRange(node.Resources);

        foreach (TrieNode child in node.Children.Values)
        {
            CollectResources(child, results);
        }
    }
}