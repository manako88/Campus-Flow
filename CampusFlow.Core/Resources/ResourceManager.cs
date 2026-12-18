using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusFlow.Core.Resources;

public class ResourceManager
{
    private class Entry
    {
        public string Key { get; set; }
        public Resource Value { get; set; }
        public Entry? Next { get; set; }

        public Entry(string key, Resource value)
        {
            Key = key;
            Value = value;
            Next = null;
        }

    }



    private readonly Entry?[] buckets;

    private int count;

    public ResourceManager(int capacity = 100)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than zero.");

        buckets = new Entry[capacity];
        count = 0;
    }
    private int GetBucketIndex(string key)
    {
        int hashCode = StringComparer.OrdinalIgnoreCase.GetHashCode(key);

        return (hashCode & 0x7fffffff) % buckets.Length;
    }

    public bool Add(Resource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource));

        string key = resource.Id.Trim();

        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Resource ID cannot be empty.");

        int index = GetBucketIndex(key);
        //get the first Entry in its linked list
        Entry? current = buckets[index];



        while (current != null)
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(current.Key, key))
                return false;

            current = current.Next;
        }

        Entry newEntry = new Entry(key, resource);

        newEntry.Next = buckets[index];
        buckets[index] = newEntry;
        //insert at first

        count++;

        return true;
    }
    public Resource? Get(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        int index = GetBucketIndex(id.Trim());

        Entry? current = buckets[index];

        while (current != null)
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(current.Key, id.Trim()))
                return current.Value;

            current = current.Next;
        }

        return null;
    }
    public bool UpdateStatus(string id, ResourceStatus newStatus)
    {
        Resource? resource = Get(id);

        if (resource == null)
            return false;

        resource.Status = newStatus;

        return true;
    }
    public bool Remove(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;

        int index = GetBucketIndex(id.Trim());

        Entry? current = buckets[index];
        Entry? previous = null;
        //Removing an Entry doesn't require shifting other entries. We simply reconnect the links.
        while (current != null)
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(current.Key, id.Trim()))
            {
                if (previous == null)
                    buckets[index] = current.Next;
                else
                    previous.Next = current.Next;

                count--;

                return true;
            }

            previous = current;
            current = current.Next;
        }

        return false;
    }
    public int Count => count;

    public List<Resource> GetAll()
    {
        List<Resource> resources = new List<Resource>();

        foreach (Entry? bucket in buckets)
        {
            Entry? current = bucket;

            while (current != null)
            {
                resources.Add(current.Value);
                current = current.Next;
            }
        }

        return resources;
    }

}
