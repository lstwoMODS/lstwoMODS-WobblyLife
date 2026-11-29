using HawkNetworking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CustomItems
{
    public class CustomNetworkBehaviour : HawkNetworkBehaviour
    {
        [ContextMenu("Generate Asset Id")]
        private void GenerateGuid() => assetID = Guid.NewGuid().ToString();
    }
}
