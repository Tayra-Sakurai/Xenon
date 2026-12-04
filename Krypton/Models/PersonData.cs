using Microsoft.Extensions.VectorData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Krypton.Models
{
    public class PersonData
    {
        [VectorStoreKey]
        public int Id { get; set; }

        [VectorStoreData(IsIndexed = true)]
        public required string Name { get; set; }

        [VectorStoreVector(768, DistanceFunction = DistanceFunction.CosineSimilarity)]
        public required string Content { get; set; }
    }
}
