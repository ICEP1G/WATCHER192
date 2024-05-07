using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Services.StrategyServices.NAS_StrategyServices.NAS_ResponseObjects
{
    public class NAS_QNAP_VolumeConfiguration
    {
        public int volume_id { get; set; }
        public int volume_ui_type { get; set; }
        public string volume_unit { get; set; }
        public string volume_name { get; set; }
        public int volume_status { get; set; }
        public int volume_avail { get; set; }
        public int capacity { get; set; }
        public int free_size { get; set; }
        public int used_size { get; set; }
        public int volume_encrypt { get; set; }
        public int volume_lock { get; set; }
        public int raid_level { get; set; }
        public int raid_disk_cnt { get; set; }
        public string raid_disk_list { get; set; }
        public int pool_vjbod { get; set; }
        public int vol_type { get; set; }
        public int pool_id { get; set; }
        public string pool_name { get; set; }
        public int raid_count { get; set; }
        public int raid_id1 { get; set; }
        public string ssd_disk_list { get; set; }
        public string pool_capacity { get; set; }
        public int pool_status { get; set; }
        public int snapshot { get; set; }
        public int snapshot_count { get; set; }
        public int FSRVP_support { get; set; }
    }
}
