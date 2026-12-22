using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AnimeStudio
{
    public class AssetInfo
    {
        public int preloadIndex;
        public int preloadSize;
        public PPtr<Object> asset;

        public AssetInfo(ObjectReader reader)
        {
            preloadIndex = reader.ReadInt32();
            preloadSize = reader.ReadInt32();
            asset = new PPtr<Object>(reader);
        }
    }

    public sealed class AssetBundle : NamedObject
    {
        public List<PPtr<Object>> m_PreloadTable;
        public List<KeyValuePair<string, AssetInfo>> m_Container;

        public IEnumerable<PPtr<Object>> GetContainerAssets(AssetInfo info)
        {
            int start = info.preloadIndex;
            int count = info.preloadSize;
            if (start < 0 || count < 0 || start > m_PreloadTable.Count - count)
            {
                Logger.Warning($"Invalid preload range: start={start}, size={count}, table={m_PreloadTable.Count}. Using available references.");
                if (start < 0 || start >= m_PreloadTable.Count || count < 0)
                {
                    yield return info.asset;
                    yield break;
                }
                count = m_PreloadTable.Count - start;
            }
            for (int i = 0; i < count; i++)
                yield return m_PreloadTable[start + i];
        }

        public AssetBundle(ObjectReader reader) : base(reader)
        {
            var m_PreloadTableSize = reader.ReadInt32();
            m_PreloadTable = new List<PPtr<Object>>();
            for (int i = 0; i < m_PreloadTableSize; i++)
            {
                m_PreloadTable.Add(new PPtr<Object>(reader));
            }

            var m_ContainerSize = reader.ReadInt32();
            m_Container = new List<KeyValuePair<string, AssetInfo>>();
            for (int i = 0; i < m_ContainerSize; i++)
            {
                m_Container.Add(new KeyValuePair<string, AssetInfo>(reader.ReadAlignedString(), new AssetInfo(reader)));
            }
        }
    }
}



