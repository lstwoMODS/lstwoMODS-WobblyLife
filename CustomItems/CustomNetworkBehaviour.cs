using HawkNetworking;
using System;
using UnityEngine;

namespace CustomItems
{
    public class CustomNetworkBehaviour : HawkNetworkBehaviour
    {
        [ContextMenu("Generate Asset Id")]
        private void GenerateGuid() => assetID = Guid.NewGuid().ToString();
    }
}
