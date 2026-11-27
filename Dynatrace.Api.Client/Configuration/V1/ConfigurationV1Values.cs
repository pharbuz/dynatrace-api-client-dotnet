namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Values of the <c>AggregationType</c> enumeration.</summary>
public static class AggregationTypeValues
{
    /// <summary><c>AVG</c>.</summary>
    public const string Avg = "AVG";

    /// <summary><c>COUNT</c>.</summary>
    public const string Count = "COUNT";

    /// <summary><c>MAX</c>.</summary>
    public const string Max = "MAX";

    /// <summary><c>MEDIAN</c>.</summary>
    public const string Median = "MEDIAN";

    /// <summary><c>MIN</c>.</summary>
    public const string Min = "MIN";

    /// <summary><c>P90</c>.</summary>
    public const string P90 = "P90";

    /// <summary><c>SUM</c>.</summary>
    public const string Sum = "SUM";

    /// <summary><c>VALUE</c>.</summary>
    public const string Value = "VALUE";
}

/// <summary>Values of the <c>AlertCondition</c> enumeration.</summary>
public static class AlertConditionValues
{
    /// <summary><c>ABOVE</c>.</summary>
    public const string Above = "ABOVE";

    /// <summary><c>BELOW</c>.</summary>
    public const string Below = "BELOW";
}

/// <summary>Values of the <c>AlertingPredefinedEvent</c> enumeration.</summary>
public static class AlertingPredefinedEventValues
{
    /// <summary><c>APPLICATION_ERROR_RATE_INCREASED</c>.</summary>
    public const string ApplicationErrorRateIncreased = "APPLICATION_ERROR_RATE_INCREASED";

    /// <summary><c>APPLICATION_SLOWDOWN</c>.</summary>
    public const string ApplicationSlowdown = "APPLICATION_SLOWDOWN";

    /// <summary><c>APPLICATION_UNEXPECTED_HIGH_LOAD</c>.</summary>
    public const string ApplicationUnexpectedHighLoad = "APPLICATION_UNEXPECTED_HIGH_LOAD";

    /// <summary><c>APPLICATION_UNEXPECTED_LOW_LOAD</c>.</summary>
    public const string ApplicationUnexpectedLowLoad = "APPLICATION_UNEXPECTED_LOW_LOAD";

    /// <summary><c>AWS_LAMBDA_HIGH_ERROR_RATE</c>.</summary>
    public const string AwsLambdaHighErrorRate = "AWS_LAMBDA_HIGH_ERROR_RATE";

    /// <summary><c>CUSTOM_APPLICATION_ERROR_RATE_INCREASED</c>.</summary>
    public const string CustomApplicationErrorRateIncreased = "CUSTOM_APPLICATION_ERROR_RATE_INCREASED";

    /// <summary><c>CUSTOM_APPLICATION_SLOWDOWN</c>.</summary>
    public const string CustomApplicationSlowdown = "CUSTOM_APPLICATION_SLOWDOWN";

    /// <summary><c>CUSTOM_APPLICATION_UNEXPECTED_HIGH_LOAD</c>.</summary>
    public const string CustomApplicationUnexpectedHighLoad = "CUSTOM_APPLICATION_UNEXPECTED_HIGH_LOAD";

    /// <summary><c>CUSTOM_APPLICATION_UNEXPECTED_LOW_LOAD</c>.</summary>
    public const string CustomApplicationUnexpectedLowLoad = "CUSTOM_APPLICATION_UNEXPECTED_LOW_LOAD";

    /// <summary><c>CUSTOM_APP_CRASH_RATE_INCREASED</c>.</summary>
    public const string CustomAppCrashRateIncreased = "CUSTOM_APP_CRASH_RATE_INCREASED";

    /// <summary><c>DATABASE_CONNECTION_FAILURE</c>.</summary>
    public const string DatabaseConnectionFailure = "DATABASE_CONNECTION_FAILURE";

    /// <summary><c>DATA_CENTER_SERVICE_PERFORMANCE_DEGRADATION</c>.</summary>
    public const string DataCenterServicePerformanceDegradation = "DATA_CENTER_SERVICE_PERFORMANCE_DEGRADATION";

    /// <summary><c>DATA_CENTER_SERVICE_UNAVAILABLE</c>.</summary>
    public const string DataCenterServiceUnavailable = "DATA_CENTER_SERVICE_UNAVAILABLE";

    /// <summary><c>EBS_VOLUME_HIGH_LATENCY</c>.</summary>
    public const string EbsVolumeHighLatency = "EBS_VOLUME_HIGH_LATENCY";

    /// <summary><c>EC2_HIGH_CPU</c>.</summary>
    public const string Ec2HighCpu = "EC2_HIGH_CPU";

    /// <summary><c>ELB_HIGH_BACKEND_ERROR_RATE</c>.</summary>
    public const string ElbHighBackendErrorRate = "ELB_HIGH_BACKEND_ERROR_RATE";

    /// <summary><c>ENTERPRICE_APPLICATION_PERFORMANCE_DEGRADATION</c>.</summary>
    public const string EnterpriceApplicationPerformanceDegradation = "ENTERPRICE_APPLICATION_PERFORMANCE_DEGRADATION";

    /// <summary><c>ENTERPRISE_APPLICATION_UNAVAILABLE</c>.</summary>
    public const string EnterpriseApplicationUnavailable = "ENTERPRISE_APPLICATION_UNAVAILABLE";

    /// <summary><c>ESXI_GUEST_ACTIVE_SWAP_WAIT</c>.</summary>
    public const string EsxiGuestActiveSwapWait = "ESXI_GUEST_ACTIVE_SWAP_WAIT";

    /// <summary><c>ESXI_GUEST_CPU_LIMIT_REACHED</c>.</summary>
    public const string EsxiGuestCpuLimitReached = "ESXI_GUEST_CPU_LIMIT_REACHED";

    /// <summary><c>ESXI_HOST_CPU_SATURATION</c>.</summary>
    public const string EsxiHostCpuSaturation = "ESXI_HOST_CPU_SATURATION";

    /// <summary><c>ESXI_HOST_DATASTORE_LOW_DISK_SPACE</c>.</summary>
    public const string EsxiHostDatastoreLowDiskSpace = "ESXI_HOST_DATASTORE_LOW_DISK_SPACE";

    /// <summary><c>ESXI_HOST_DISK_QUEUE_SLOW</c>.</summary>
    public const string EsxiHostDiskQueueSlow = "ESXI_HOST_DISK_QUEUE_SLOW";

    /// <summary><c>ESXI_HOST_DISK_SLOW</c>.</summary>
    public const string EsxiHostDiskSlow = "ESXI_HOST_DISK_SLOW";

    /// <summary><c>ESXI_HOST_MEMORY_SATURATION</c>.</summary>
    public const string EsxiHostMemorySaturation = "ESXI_HOST_MEMORY_SATURATION";

    /// <summary><c>ESXI_HOST_NETWORK_PROBLEMS</c>.</summary>
    public const string EsxiHostNetworkProblems = "ESXI_HOST_NETWORK_PROBLEMS";

    /// <summary><c>ESXI_HOST_OVERLOADED_STORAGE</c>.</summary>
    public const string EsxiHostOverloadedStorage = "ESXI_HOST_OVERLOADED_STORAGE";

    /// <summary><c>ESXI_VM_IMPACT_HOST_CPU_SATURATION</c>.</summary>
    public const string EsxiVmImpactHostCpuSaturation = "ESXI_VM_IMPACT_HOST_CPU_SATURATION";

    /// <summary><c>ESXI_VM_IMPACT_HOST_MEMORY_SATURATION</c>.</summary>
    public const string EsxiVmImpactHostMemorySaturation = "ESXI_VM_IMPACT_HOST_MEMORY_SATURATION";

    /// <summary><c>EXTERNAL_SYNTHETIC_TEST_OUTAGE</c>.</summary>
    public const string ExternalSyntheticTestOutage = "EXTERNAL_SYNTHETIC_TEST_OUTAGE";

    /// <summary><c>EXTERNAL_SYNTHETIC_TEST_SLOWDOWN</c>.</summary>
    public const string ExternalSyntheticTestSlowdown = "EXTERNAL_SYNTHETIC_TEST_SLOWDOWN";

    /// <summary><c>HOST_OF_SERVICE_UNAVAILABLE</c>.</summary>
    public const string HostOfServiceUnavailable = "HOST_OF_SERVICE_UNAVAILABLE";

    /// <summary><c>HTTP_CHECK_GLOBAL_OUTAGE</c>.</summary>
    public const string HttpCheckGlobalOutage = "HTTP_CHECK_GLOBAL_OUTAGE";

    /// <summary><c>HTTP_CHECK_LOCAL_OUTAGE</c>.</summary>
    public const string HttpCheckLocalOutage = "HTTP_CHECK_LOCAL_OUTAGE";

    /// <summary><c>HTTP_CHECK_TEST_LOCATION_SLOWDOWN</c>.</summary>
    public const string HttpCheckTestLocationSlowdown = "HTTP_CHECK_TEST_LOCATION_SLOWDOWN";

    /// <summary><c>MOBILE_APPLICATION_ERROR_RATE_INCREASED</c>.</summary>
    public const string MobileApplicationErrorRateIncreased = "MOBILE_APPLICATION_ERROR_RATE_INCREASED";

    /// <summary><c>MOBILE_APPLICATION_SLOWDOWN</c>.</summary>
    public const string MobileApplicationSlowdown = "MOBILE_APPLICATION_SLOWDOWN";

    /// <summary><c>MOBILE_APPLICATION_UNEXPECTED_HIGH_LOAD</c>.</summary>
    public const string MobileApplicationUnexpectedHighLoad = "MOBILE_APPLICATION_UNEXPECTED_HIGH_LOAD";

    /// <summary><c>MOBILE_APPLICATION_UNEXPECTED_LOW_LOAD</c>.</summary>
    public const string MobileApplicationUnexpectedLowLoad = "MOBILE_APPLICATION_UNEXPECTED_LOW_LOAD";

    /// <summary><c>MOBILE_APP_CRASH_RATE_INCREASED</c>.</summary>
    public const string MobileAppCrashRateIncreased = "MOBILE_APP_CRASH_RATE_INCREASED";

    /// <summary><c>MONITORING_UNAVAILABLE</c>.</summary>
    public const string MonitoringUnavailable = "MONITORING_UNAVAILABLE";

    /// <summary><c>OSI_DISK_LOW_INODES</c>.</summary>
    public const string OsiDiskLowInodes = "OSI_DISK_LOW_INODES";

    /// <summary><c>OSI_GRACEFULLY_SHUTDOWN</c>.</summary>
    public const string OsiGracefullyShutdown = "OSI_GRACEFULLY_SHUTDOWN";

    /// <summary><c>OSI_HIGH_CPU</c>.</summary>
    public const string OsiHighCpu = "OSI_HIGH_CPU";

    /// <summary><c>OSI_HIGH_MEMORY</c>.</summary>
    public const string OsiHighMemory = "OSI_HIGH_MEMORY";

    /// <summary><c>OSI_LOW_DISK_SPACE</c>.</summary>
    public const string OsiLowDiskSpace = "OSI_LOW_DISK_SPACE";

    /// <summary><c>OSI_NIC_DROPPED_PACKETS_HIGH</c>.</summary>
    public const string OsiNicDroppedPacketsHigh = "OSI_NIC_DROPPED_PACKETS_HIGH";

    /// <summary><c>OSI_NIC_ERRORS_HIGH</c>.</summary>
    public const string OsiNicErrorsHigh = "OSI_NIC_ERRORS_HIGH";

    /// <summary><c>OSI_NIC_UTILIZATION_HIGH</c>.</summary>
    public const string OsiNicUtilizationHigh = "OSI_NIC_UTILIZATION_HIGH";

    /// <summary><c>OSI_SLOW_DISK</c>.</summary>
    public const string OsiSlowDisk = "OSI_SLOW_DISK";

    /// <summary><c>OSI_UNEXPECTEDLY_UNAVAILABLE</c>.</summary>
    public const string OsiUnexpectedlyUnavailable = "OSI_UNEXPECTEDLY_UNAVAILABLE";

    /// <summary><c>PGI_OF_SERVICE_UNAVAILABLE</c>.</summary>
    public const string PgiOfServiceUnavailable = "PGI_OF_SERVICE_UNAVAILABLE";

    /// <summary><c>PGI_UNAVAILABLE</c>.</summary>
    public const string PgiUnavailable = "PGI_UNAVAILABLE";

    /// <summary><c>PG_LOW_INSTANCE_COUNT</c>.</summary>
    public const string PgLowInstanceCount = "PG_LOW_INSTANCE_COUNT";

    /// <summary><c>PROCESS_CRASHED</c>.</summary>
    public const string ProcessCrashed = "PROCESS_CRASHED";

    /// <summary><c>PROCESS_HIGH_GC_ACTIVITY</c>.</summary>
    public const string ProcessHighGcActivity = "PROCESS_HIGH_GC_ACTIVITY";

    /// <summary><c>PROCESS_MEMORY_RESOURCE_EXHAUSTED</c>.</summary>
    public const string ProcessMemoryResourceExhausted = "PROCESS_MEMORY_RESOURCE_EXHAUSTED";

    /// <summary><c>PROCESS_NA_HIGH_CONN_FAIL_RATE</c>.</summary>
    public const string ProcessNaHighConnFailRate = "PROCESS_NA_HIGH_CONN_FAIL_RATE";

    /// <summary><c>PROCESS_NA_HIGH_LOSS_RATE</c>.</summary>
    public const string ProcessNaHighLossRate = "PROCESS_NA_HIGH_LOSS_RATE";

    /// <summary><c>PROCESS_THREADS_RESOURCE_EXHAUSTED</c>.</summary>
    public const string ProcessThreadsResourceExhausted = "PROCESS_THREADS_RESOURCE_EXHAUSTED";

    /// <summary><c>RDS_HIGH_CPU</c>.</summary>
    public const string RdsHighCpu = "RDS_HIGH_CPU";

    /// <summary><c>RDS_HIGH_LATENCY</c>.</summary>
    public const string RdsHighLatency = "RDS_HIGH_LATENCY";

    /// <summary><c>RDS_LOW_MEMORY</c>.</summary>
    public const string RdsLowMemory = "RDS_LOW_MEMORY";

    /// <summary><c>RDS_LOW_STORAGE_SPACE</c>.</summary>
    public const string RdsLowStorageSpace = "RDS_LOW_STORAGE_SPACE";

    /// <summary><c>RDS_OF_SERVICE_UNAVAILABLE</c>.</summary>
    public const string RdsOfServiceUnavailable = "RDS_OF_SERVICE_UNAVAILABLE";

    /// <summary><c>RDS_RESTART_SEQUENCE</c>.</summary>
    public const string RdsRestartSequence = "RDS_RESTART_SEQUENCE";

    /// <summary><c>SERVICE_ERROR_RATE_INCREASED</c>.</summary>
    public const string ServiceErrorRateIncreased = "SERVICE_ERROR_RATE_INCREASED";

    /// <summary><c>SERVICE_SLOWDOWN</c>.</summary>
    public const string ServiceSlowdown = "SERVICE_SLOWDOWN";

    /// <summary><c>SERVICE_UNEXPECTED_HIGH_LOAD</c>.</summary>
    public const string ServiceUnexpectedHighLoad = "SERVICE_UNEXPECTED_HIGH_LOAD";

    /// <summary><c>SERVICE_UNEXPECTED_LOW_LOAD</c>.</summary>
    public const string ServiceUnexpectedLowLoad = "SERVICE_UNEXPECTED_LOW_LOAD";

    /// <summary><c>SYNTHETIC_GLOBAL_OUTAGE</c>.</summary>
    public const string SyntheticGlobalOutage = "SYNTHETIC_GLOBAL_OUTAGE";

    /// <summary><c>SYNTHETIC_LOCAL_OUTAGE</c>.</summary>
    public const string SyntheticLocalOutage = "SYNTHETIC_LOCAL_OUTAGE";

    /// <summary><c>SYNTHETIC_NODE_OUTAGE</c>.</summary>
    public const string SyntheticNodeOutage = "SYNTHETIC_NODE_OUTAGE";

    /// <summary><c>SYNTHETIC_PRIVATE_LOCATION_OUTAGE</c>.</summary>
    public const string SyntheticPrivateLocationOutage = "SYNTHETIC_PRIVATE_LOCATION_OUTAGE";

    /// <summary><c>SYNTHETIC_TEST_LOCATION_SLOWDOWN</c>.</summary>
    public const string SyntheticTestLocationSlowdown = "SYNTHETIC_TEST_LOCATION_SLOWDOWN";
}

/// <summary>Values of the <c>AutoUpdateSetting</c> enumeration.</summary>
public static class AutoUpdateSettingValues
{
    /// <summary><c>ENABLED</c>.</summary>
    public const string Enabled = "ENABLED";

    /// <summary><c>DISABLED</c>.</summary>
    public const string Disabled = "DISABLED";

    /// <summary><c>INHERITED</c>.</summary>
    public const string Inherited = "INHERITED";
}

/// <summary>Values of the <c>ComparisonBasicType</c> enumeration.</summary>
public static class ComparisonBasicTypeValues
{
    /// <summary><c>APPLICATION_TYPE</c>.</summary>
    public const string ApplicationType = "APPLICATION_TYPE";

    /// <summary><c>AZURE_COMPUTE_MODE</c>.</summary>
    public const string AzureComputeMode = "AZURE_COMPUTE_MODE";

    /// <summary><c>AZURE_SKU</c>.</summary>
    public const string AzureSku = "AZURE_SKU";

    /// <summary><c>BITNESS</c>.</summary>
    public const string Bitness = "BITNESS";

    /// <summary><c>CLOUD_TYPE</c>.</summary>
    public const string CloudType = "CLOUD_TYPE";

    /// <summary><c>CUSTOM_APPLICATION_TYPE</c>.</summary>
    public const string CustomApplicationType = "CUSTOM_APPLICATION_TYPE";

    /// <summary><c>DATABASE_TOPOLOGY</c>.</summary>
    public const string DatabaseTopology = "DATABASE_TOPOLOGY";

    /// <summary><c>DCRUM_DECODER_TYPE</c>.</summary>
    public const string DcrumDecoderType = "DCRUM_DECODER_TYPE";

    /// <summary><c>ENTITY_ID</c>.</summary>
    public const string EntityId = "ENTITY_ID";

    /// <summary><c>HYPERVISOR_TYPE</c>.</summary>
    public const string HypervisorType = "HYPERVISOR_TYPE";

    /// <summary><c>INDEXED_NAME</c>.</summary>
    public const string IndexedName = "INDEXED_NAME";

    /// <summary><c>INDEXED_STRING</c>.</summary>
    public const string IndexedString = "INDEXED_STRING";

    /// <summary><c>INDEXED_TAG</c>.</summary>
    public const string IndexedTag = "INDEXED_TAG";

    /// <summary><c>INTEGER</c>.</summary>
    public const string IntegerType = "INTEGER";

    /// <summary><c>IP_ADDRESS</c>.</summary>
    public const string IpAddress = "IP_ADDRESS";

    /// <summary><c>MOBILE_PLATFORM</c>.</summary>
    public const string MobilePlatform = "MOBILE_PLATFORM";

    /// <summary><c>OS_ARCHITECTURE</c>.</summary>
    public const string OsArchitecture = "OS_ARCHITECTURE";

    /// <summary><c>OS_TYPE</c>.</summary>
    public const string OsType = "OS_TYPE";

    /// <summary><c>PAAS_TYPE</c>.</summary>
    public const string PaasType = "PAAS_TYPE";

    /// <summary><c>SERVICE_TOPOLOGY</c>.</summary>
    public const string ServiceTopology = "SERVICE_TOPOLOGY";

    /// <summary><c>SERVICE_TYPE</c>.</summary>
    public const string ServiceType = "SERVICE_TYPE";

    /// <summary><c>SIMPLE_HOST_TECH</c>.</summary>
    public const string SimpleHostTech = "SIMPLE_HOST_TECH";

    /// <summary><c>SIMPLE_TECH</c>.</summary>
    public const string SimpleTech = "SIMPLE_TECH";

    /// <summary><c>STRING</c>.</summary>
    public const string StringType = "STRING";

    /// <summary><c>SYNTHETIC_ENGINE_TYPE</c>.</summary>
    public const string SyntheticEngineType = "SYNTHETIC_ENGINE_TYPE";

    /// <summary><c>TAG</c>.</summary>
    public const string Tag = "TAG";
}

/// <summary>Values of the <c>ConditionKeyAttribute</c> enumeration.</summary>
public static class ConditionKeyAttributeValues
{
    /// <summary><c>APPMON_SERVER_NAME</c>.</summary>
    public const string AppmonServerName = "APPMON_SERVER_NAME";

    /// <summary><c>APPMON_SYSTEM_PROFILE_NAME</c>.</summary>
    public const string AppmonSystemProfileName = "APPMON_SYSTEM_PROFILE_NAME";

    /// <summary><c>AWS_ACCOUNT_ID</c>.</summary>
    public const string AwsAccountId = "AWS_ACCOUNT_ID";

    /// <summary><c>AWS_ACCOUNT_NAME</c>.</summary>
    public const string AwsAccountName = "AWS_ACCOUNT_NAME";

    /// <summary><c>AWS_APPLICATION_LOAD_BALANCER_NAME</c>.</summary>
    public const string AwsApplicationLoadBalancerName = "AWS_APPLICATION_LOAD_BALANCER_NAME";

    /// <summary><c>AWS_APPLICATION_LOAD_BALANCER_TAGS</c>.</summary>
    public const string AwsApplicationLoadBalancerTags = "AWS_APPLICATION_LOAD_BALANCER_TAGS";

    /// <summary><c>AWS_AUTO_SCALING_GROUP_NAME</c>.</summary>
    public const string AwsAutoScalingGroupName = "AWS_AUTO_SCALING_GROUP_NAME";

    /// <summary><c>AWS_AUTO_SCALING_GROUP_TAGS</c>.</summary>
    public const string AwsAutoScalingGroupTags = "AWS_AUTO_SCALING_GROUP_TAGS";

    /// <summary><c>AWS_AVAILABILITY_ZONE_NAME</c>.</summary>
    public const string AwsAvailabilityZoneName = "AWS_AVAILABILITY_ZONE_NAME";

    /// <summary><c>AWS_CLASSIC_LOAD_BALANCER_FRONTEND_PORTS</c>.</summary>
    public const string AwsClassicLoadBalancerFrontendPorts = "AWS_CLASSIC_LOAD_BALANCER_FRONTEND_PORTS";

    /// <summary><c>AWS_CLASSIC_LOAD_BALANCER_NAME</c>.</summary>
    public const string AwsClassicLoadBalancerName = "AWS_CLASSIC_LOAD_BALANCER_NAME";

    /// <summary><c>AWS_CLASSIC_LOAD_BALANCER_TAGS</c>.</summary>
    public const string AwsClassicLoadBalancerTags = "AWS_CLASSIC_LOAD_BALANCER_TAGS";

    /// <summary><c>AWS_NETWORK_LOAD_BALANCER_NAME</c>.</summary>
    public const string AwsNetworkLoadBalancerName = "AWS_NETWORK_LOAD_BALANCER_NAME";

    /// <summary><c>AWS_NETWORK_LOAD_BALANCER_TAGS</c>.</summary>
    public const string AwsNetworkLoadBalancerTags = "AWS_NETWORK_LOAD_BALANCER_TAGS";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE_DB_NAME</c>.</summary>
    public const string AwsRelationalDatabaseServiceDbName = "AWS_RELATIONAL_DATABASE_SERVICE_DB_NAME";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE_ENDPOINT</c>.</summary>
    public const string AwsRelationalDatabaseServiceEndpoint = "AWS_RELATIONAL_DATABASE_SERVICE_ENDPOINT";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE_ENGINE</c>.</summary>
    public const string AwsRelationalDatabaseServiceEngine = "AWS_RELATIONAL_DATABASE_SERVICE_ENGINE";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE_INSTANCE_CLASS</c>.</summary>
    public const string AwsRelationalDatabaseServiceInstanceClass = "AWS_RELATIONAL_DATABASE_SERVICE_INSTANCE_CLASS";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE_NAME</c>.</summary>
    public const string AwsRelationalDatabaseServiceName = "AWS_RELATIONAL_DATABASE_SERVICE_NAME";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE_PORT</c>.</summary>
    public const string AwsRelationalDatabaseServicePort = "AWS_RELATIONAL_DATABASE_SERVICE_PORT";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE_TAGS</c>.</summary>
    public const string AwsRelationalDatabaseServiceTags = "AWS_RELATIONAL_DATABASE_SERVICE_TAGS";

    /// <summary><c>AZURE_ENTITY_NAME</c>.</summary>
    public const string AzureEntityName = "AZURE_ENTITY_NAME";

    /// <summary><c>AZURE_ENTITY_TAGS</c>.</summary>
    public const string AzureEntityTags = "AZURE_ENTITY_TAGS";

    /// <summary><c>AZURE_MGMT_GROUP_NAME</c>.</summary>
    public const string AzureMgmtGroupName = "AZURE_MGMT_GROUP_NAME";

    /// <summary><c>AZURE_MGMT_GROUP_UUID</c>.</summary>
    public const string AzureMgmtGroupUuid = "AZURE_MGMT_GROUP_UUID";

    /// <summary><c>AZURE_REGION_NAME</c>.</summary>
    public const string AzureRegionName = "AZURE_REGION_NAME";

    /// <summary><c>AZURE_SCALE_SET_NAME</c>.</summary>
    public const string AzureScaleSetName = "AZURE_SCALE_SET_NAME";

    /// <summary><c>AZURE_SUBSCRIPTION_NAME</c>.</summary>
    public const string AzureSubscriptionName = "AZURE_SUBSCRIPTION_NAME";

    /// <summary><c>AZURE_SUBSCRIPTION_UUID</c>.</summary>
    public const string AzureSubscriptionUuid = "AZURE_SUBSCRIPTION_UUID";

    /// <summary><c>AZURE_TENANT_NAME</c>.</summary>
    public const string AzureTenantName = "AZURE_TENANT_NAME";

    /// <summary><c>AZURE_TENANT_UUID</c>.</summary>
    public const string AzureTenantUuid = "AZURE_TENANT_UUID";

    /// <summary><c>AZURE_VM_NAME</c>.</summary>
    public const string AzureVmName = "AZURE_VM_NAME";

    /// <summary><c>BROWSER_MONITOR_NAME</c>.</summary>
    public const string BrowserMonitorName = "BROWSER_MONITOR_NAME";

    /// <summary><c>BROWSER_MONITOR_TAGS</c>.</summary>
    public const string BrowserMonitorTags = "BROWSER_MONITOR_TAGS";

    /// <summary><c>CLOUD_APPLICATION_LABELS</c>.</summary>
    public const string CloudApplicationLabels = "CLOUD_APPLICATION_LABELS";

    /// <summary><c>CLOUD_APPLICATION_NAME</c>.</summary>
    public const string CloudApplicationName = "CLOUD_APPLICATION_NAME";

    /// <summary><c>CLOUD_APPLICATION_NAMESPACE_LABELS</c>.</summary>
    public const string CloudApplicationNamespaceLabels = "CLOUD_APPLICATION_NAMESPACE_LABELS";

    /// <summary><c>CLOUD_APPLICATION_NAMESPACE_NAME</c>.</summary>
    public const string CloudApplicationNamespaceName = "CLOUD_APPLICATION_NAMESPACE_NAME";

    /// <summary><c>CLOUD_FOUNDRY_FOUNDATION_NAME</c>.</summary>
    public const string CloudFoundryFoundationName = "CLOUD_FOUNDRY_FOUNDATION_NAME";

    /// <summary><c>CLOUD_FOUNDRY_ORG_NAME</c>.</summary>
    public const string CloudFoundryOrgName = "CLOUD_FOUNDRY_ORG_NAME";

    /// <summary><c>CUSTOM_APPLICATION_NAME</c>.</summary>
    public const string CustomApplicationName = "CUSTOM_APPLICATION_NAME";

    /// <summary><c>CUSTOM_APPLICATION_PLATFORM</c>.</summary>
    public const string CustomApplicationPlatform = "CUSTOM_APPLICATION_PLATFORM";

    /// <summary><c>CUSTOM_APPLICATION_TAGS</c>.</summary>
    public const string CustomApplicationTags = "CUSTOM_APPLICATION_TAGS";

    /// <summary><c>CUSTOM_APPLICATION_TYPE</c>.</summary>
    public const string CustomApplicationType = "CUSTOM_APPLICATION_TYPE";

    /// <summary><c>CUSTOM_DEVICE_DETECTED_NAME</c>.</summary>
    public const string CustomDeviceDetectedName = "CUSTOM_DEVICE_DETECTED_NAME";

    /// <summary><c>CUSTOM_DEVICE_DNS_ADDRESS</c>.</summary>
    public const string CustomDeviceDnsAddress = "CUSTOM_DEVICE_DNS_ADDRESS";

    /// <summary><c>CUSTOM_DEVICE_GROUP_NAME</c>.</summary>
    public const string CustomDeviceGroupName = "CUSTOM_DEVICE_GROUP_NAME";

    /// <summary><c>CUSTOM_DEVICE_GROUP_TAGS</c>.</summary>
    public const string CustomDeviceGroupTags = "CUSTOM_DEVICE_GROUP_TAGS";

    /// <summary><c>CUSTOM_DEVICE_IP_ADDRESS</c>.</summary>
    public const string CustomDeviceIpAddress = "CUSTOM_DEVICE_IP_ADDRESS";

    /// <summary><c>CUSTOM_DEVICE_METADATA</c>.</summary>
    public const string CustomDeviceMetadata = "CUSTOM_DEVICE_METADATA";

    /// <summary><c>CUSTOM_DEVICE_NAME</c>.</summary>
    public const string CustomDeviceName = "CUSTOM_DEVICE_NAME";

    /// <summary><c>CUSTOM_DEVICE_PORT</c>.</summary>
    public const string CustomDevicePort = "CUSTOM_DEVICE_PORT";

    /// <summary><c>CUSTOM_DEVICE_TAGS</c>.</summary>
    public const string CustomDeviceTags = "CUSTOM_DEVICE_TAGS";

    /// <summary><c>CUSTOM_DEVICE_TECHNOLOGY</c>.</summary>
    public const string CustomDeviceTechnology = "CUSTOM_DEVICE_TECHNOLOGY";

    /// <summary><c>DATA_CENTER_SERVICE_DECODER_TYPE</c>.</summary>
    public const string DataCenterServiceDecoderType = "DATA_CENTER_SERVICE_DECODER_TYPE";

    /// <summary><c>DATA_CENTER_SERVICE_IP_ADDRESS</c>.</summary>
    public const string DataCenterServiceIpAddress = "DATA_CENTER_SERVICE_IP_ADDRESS";

    /// <summary><c>DATA_CENTER_SERVICE_METADATA</c>.</summary>
    public const string DataCenterServiceMetadata = "DATA_CENTER_SERVICE_METADATA";

    /// <summary><c>DATA_CENTER_SERVICE_NAME</c>.</summary>
    public const string DataCenterServiceName = "DATA_CENTER_SERVICE_NAME";

    /// <summary><c>DATA_CENTER_SERVICE_PORT</c>.</summary>
    public const string DataCenterServicePort = "DATA_CENTER_SERVICE_PORT";

    /// <summary><c>DATA_CENTER_SERVICE_TAGS</c>.</summary>
    public const string DataCenterServiceTags = "DATA_CENTER_SERVICE_TAGS";

    /// <summary><c>DOCKER_CONTAINER_NAME</c>.</summary>
    public const string DockerContainerName = "DOCKER_CONTAINER_NAME";

    /// <summary><c>DOCKER_FULL_IMAGE_NAME</c>.</summary>
    public const string DockerFullImageName = "DOCKER_FULL_IMAGE_NAME";

    /// <summary><c>DOCKER_IMAGE_VERSION</c>.</summary>
    public const string DockerImageVersion = "DOCKER_IMAGE_VERSION";

    /// <summary><c>DOCKER_STRIPPED_IMAGE_NAME</c>.</summary>
    public const string DockerStrippedImageName = "DOCKER_STRIPPED_IMAGE_NAME";

    /// <summary><c>EC2_INSTANCE_AMI_ID</c>.</summary>
    public const string Ec2InstanceAmiId = "EC2_INSTANCE_AMI_ID";

    /// <summary><c>EC2_INSTANCE_AWS_INSTANCE_TYPE</c>.</summary>
    public const string Ec2InstanceAwsInstanceType = "EC2_INSTANCE_AWS_INSTANCE_TYPE";

    /// <summary><c>EC2_INSTANCE_AWS_SECURITY_GROUP</c>.</summary>
    public const string Ec2InstanceAwsSecurityGroup = "EC2_INSTANCE_AWS_SECURITY_GROUP";

    /// <summary><c>EC2_INSTANCE_BEANSTALK_ENV_NAME</c>.</summary>
    public const string Ec2InstanceBeanstalkEnvName = "EC2_INSTANCE_BEANSTALK_ENV_NAME";

    /// <summary><c>EC2_INSTANCE_ID</c>.</summary>
    public const string Ec2InstanceId = "EC2_INSTANCE_ID";

    /// <summary><c>EC2_INSTANCE_NAME</c>.</summary>
    public const string Ec2InstanceName = "EC2_INSTANCE_NAME";

    /// <summary><c>EC2_INSTANCE_PRIVATE_HOST_NAME</c>.</summary>
    public const string Ec2InstancePrivateHostName = "EC2_INSTANCE_PRIVATE_HOST_NAME";

    /// <summary><c>EC2_INSTANCE_PUBLIC_HOST_NAME</c>.</summary>
    public const string Ec2InstancePublicHostName = "EC2_INSTANCE_PUBLIC_HOST_NAME";

    /// <summary><c>EC2_INSTANCE_TAGS</c>.</summary>
    public const string Ec2InstanceTags = "EC2_INSTANCE_TAGS";

    /// <summary><c>ENTERPRISE_APPLICATION_DECODER_TYPE</c>.</summary>
    public const string EnterpriseApplicationDecoderType = "ENTERPRISE_APPLICATION_DECODER_TYPE";

    /// <summary><c>ENTERPRISE_APPLICATION_IP_ADDRESS</c>.</summary>
    public const string EnterpriseApplicationIpAddress = "ENTERPRISE_APPLICATION_IP_ADDRESS";

    /// <summary><c>ENTERPRISE_APPLICATION_METADATA</c>.</summary>
    public const string EnterpriseApplicationMetadata = "ENTERPRISE_APPLICATION_METADATA";

    /// <summary><c>ENTERPRISE_APPLICATION_NAME</c>.</summary>
    public const string EnterpriseApplicationName = "ENTERPRISE_APPLICATION_NAME";

    /// <summary><c>ENTERPRISE_APPLICATION_PORT</c>.</summary>
    public const string EnterpriseApplicationPort = "ENTERPRISE_APPLICATION_PORT";

    /// <summary><c>ENTERPRISE_APPLICATION_TAGS</c>.</summary>
    public const string EnterpriseApplicationTags = "ENTERPRISE_APPLICATION_TAGS";

    /// <summary><c>ESXI_HOST_CLUSTER_NAME</c>.</summary>
    public const string EsxiHostClusterName = "ESXI_HOST_CLUSTER_NAME";

    /// <summary><c>ESXI_HOST_HARDWARE_MODEL</c>.</summary>
    public const string EsxiHostHardwareModel = "ESXI_HOST_HARDWARE_MODEL";

    /// <summary><c>ESXI_HOST_HARDWARE_VENDOR</c>.</summary>
    public const string EsxiHostHardwareVendor = "ESXI_HOST_HARDWARE_VENDOR";

    /// <summary><c>ESXI_HOST_NAME</c>.</summary>
    public const string EsxiHostName = "ESXI_HOST_NAME";

    /// <summary><c>ESXI_HOST_PRODUCT_NAME</c>.</summary>
    public const string EsxiHostProductName = "ESXI_HOST_PRODUCT_NAME";

    /// <summary><c>ESXI_HOST_PRODUCT_VERSION</c>.</summary>
    public const string EsxiHostProductVersion = "ESXI_HOST_PRODUCT_VERSION";

    /// <summary><c>ESXI_HOST_TAGS</c>.</summary>
    public const string EsxiHostTags = "ESXI_HOST_TAGS";

    /// <summary><c>EXTERNAL_MONITOR_ENGINE_DESCRIPTION</c>.</summary>
    public const string ExternalMonitorEngineDescription = "EXTERNAL_MONITOR_ENGINE_DESCRIPTION";

    /// <summary><c>EXTERNAL_MONITOR_ENGINE_NAME</c>.</summary>
    public const string ExternalMonitorEngineName = "EXTERNAL_MONITOR_ENGINE_NAME";

    /// <summary><c>EXTERNAL_MONITOR_ENGINE_TYPE</c>.</summary>
    public const string ExternalMonitorEngineType = "EXTERNAL_MONITOR_ENGINE_TYPE";

    /// <summary><c>EXTERNAL_MONITOR_NAME</c>.</summary>
    public const string ExternalMonitorName = "EXTERNAL_MONITOR_NAME";

    /// <summary><c>EXTERNAL_MONITOR_TAGS</c>.</summary>
    public const string ExternalMonitorTags = "EXTERNAL_MONITOR_TAGS";

    /// <summary><c>GEOLOCATION_SITE_NAME</c>.</summary>
    public const string GeolocationSiteName = "GEOLOCATION_SITE_NAME";

    /// <summary><c>GOOGLE_CLOUD_PLATFORM_ZONE_NAME</c>.</summary>
    public const string GoogleCloudPlatformZoneName = "GOOGLE_CLOUD_PLATFORM_ZONE_NAME";

    /// <summary><c>GOOGLE_COMPUTE_INSTANCE_ID</c>.</summary>
    public const string GoogleComputeInstanceId = "GOOGLE_COMPUTE_INSTANCE_ID";

    /// <summary><c>GOOGLE_COMPUTE_INSTANCE_MACHINE_TYPE</c>.</summary>
    public const string GoogleComputeInstanceMachineType = "GOOGLE_COMPUTE_INSTANCE_MACHINE_TYPE";

    /// <summary><c>GOOGLE_COMPUTE_INSTANCE_NAME</c>.</summary>
    public const string GoogleComputeInstanceName = "GOOGLE_COMPUTE_INSTANCE_NAME";

    /// <summary><c>GOOGLE_COMPUTE_INSTANCE_PROJECT</c>.</summary>
    public const string GoogleComputeInstanceProject = "GOOGLE_COMPUTE_INSTANCE_PROJECT";

    /// <summary><c>GOOGLE_COMPUTE_INSTANCE_PROJECT_ID</c>.</summary>
    public const string GoogleComputeInstanceProjectId = "GOOGLE_COMPUTE_INSTANCE_PROJECT_ID";

    /// <summary><c>GOOGLE_COMPUTE_INSTANCE_PUBLIC_IP_ADDRESSES</c>.</summary>
    public const string GoogleComputeInstancePublicIpAddresses = "GOOGLE_COMPUTE_INSTANCE_PUBLIC_IP_ADDRESSES";

    /// <summary><c>HOST_AIX_LOGICAL_CPU_COUNT</c>.</summary>
    public const string HostAixLogicalCpuCount = "HOST_AIX_LOGICAL_CPU_COUNT";

    /// <summary><c>HOST_AIX_SIMULTANEOUS_THREADS</c>.</summary>
    public const string HostAixSimultaneousThreads = "HOST_AIX_SIMULTANEOUS_THREADS";

    /// <summary><c>HOST_AIX_VIRTUAL_CPU_COUNT</c>.</summary>
    public const string HostAixVirtualCpuCount = "HOST_AIX_VIRTUAL_CPU_COUNT";

    /// <summary><c>HOST_ARCHITECTURE</c>.</summary>
    public const string HostArchitecture = "HOST_ARCHITECTURE";

    /// <summary><c>HOST_AWS_NAME_TAG</c>.</summary>
    public const string HostAwsNameTag = "HOST_AWS_NAME_TAG";

    /// <summary><c>HOST_AZURE_COMPUTE_MODE</c>.</summary>
    public const string HostAzureComputeMode = "HOST_AZURE_COMPUTE_MODE";

    /// <summary><c>HOST_AZURE_SKU</c>.</summary>
    public const string HostAzureSku = "HOST_AZURE_SKU";

    /// <summary><c>HOST_AZURE_WEB_APPLICATION_HOST_NAMES</c>.</summary>
    public const string HostAzureWebApplicationHostNames = "HOST_AZURE_WEB_APPLICATION_HOST_NAMES";

    /// <summary><c>HOST_AZURE_WEB_APPLICATION_SITE_NAMES</c>.</summary>
    public const string HostAzureWebApplicationSiteNames = "HOST_AZURE_WEB_APPLICATION_SITE_NAMES";

    /// <summary><c>HOST_BITNESS</c>.</summary>
    public const string HostBitness = "HOST_BITNESS";

    /// <summary><c>HOST_BOSH_AVAILABILITY_ZONE</c>.</summary>
    public const string HostBoshAvailabilityZone = "HOST_BOSH_AVAILABILITY_ZONE";

    /// <summary><c>HOST_BOSH_DEPLOYMENT_ID</c>.</summary>
    public const string HostBoshDeploymentId = "HOST_BOSH_DEPLOYMENT_ID";

    /// <summary><c>HOST_BOSH_INSTANCE_ID</c>.</summary>
    public const string HostBoshInstanceId = "HOST_BOSH_INSTANCE_ID";

    /// <summary><c>HOST_BOSH_INSTANCE_NAME</c>.</summary>
    public const string HostBoshInstanceName = "HOST_BOSH_INSTANCE_NAME";

    /// <summary><c>HOST_BOSH_NAME</c>.</summary>
    public const string HostBoshName = "HOST_BOSH_NAME";

    /// <summary><c>HOST_BOSH_STEMCELL_VERSION</c>.</summary>
    public const string HostBoshStemcellVersion = "HOST_BOSH_STEMCELL_VERSION";

    /// <summary><c>HOST_CLOUD_TYPE</c>.</summary>
    public const string HostCloudType = "HOST_CLOUD_TYPE";

    /// <summary><c>HOST_CPU_CORES</c>.</summary>
    public const string HostCpuCores = "HOST_CPU_CORES";

    /// <summary><c>HOST_CUSTOM_METADATA</c>.</summary>
    public const string HostCustomMetadata = "HOST_CUSTOM_METADATA";

    /// <summary><c>HOST_DETECTED_NAME</c>.</summary>
    public const string HostDetectedName = "HOST_DETECTED_NAME";

    /// <summary><c>HOST_GROUP_ID</c>.</summary>
    public const string HostGroupId = "HOST_GROUP_ID";

    /// <summary><c>HOST_GROUP_NAME</c>.</summary>
    public const string HostGroupName = "HOST_GROUP_NAME";

    /// <summary><c>HOST_HYPERVISOR_TYPE</c>.</summary>
    public const string HostHypervisorType = "HOST_HYPERVISOR_TYPE";

    /// <summary><c>HOST_IP_ADDRESS</c>.</summary>
    public const string HostIpAddress = "HOST_IP_ADDRESS";

    /// <summary><c>HOST_KUBERNETES_LABELS</c>.</summary>
    public const string HostKubernetesLabels = "HOST_KUBERNETES_LABELS";

    /// <summary><c>HOST_LOGICAL_CPU_CORES</c>.</summary>
    public const string HostLogicalCpuCores = "HOST_LOGICAL_CPU_CORES";

    /// <summary><c>HOST_NAME</c>.</summary>
    public const string HostName = "HOST_NAME";

    /// <summary><c>HOST_ONEAGENT_CUSTOM_HOST_NAME</c>.</summary>
    public const string HostOneagentCustomHostName = "HOST_ONEAGENT_CUSTOM_HOST_NAME";

    /// <summary><c>HOST_OS_TYPE</c>.</summary>
    public const string HostOsType = "HOST_OS_TYPE";

    /// <summary><c>HOST_OS_VERSION</c>.</summary>
    public const string HostOsVersion = "HOST_OS_VERSION";

    /// <summary><c>HOST_PAAS_MEMORY_LIMIT</c>.</summary>
    public const string HostPaasMemoryLimit = "HOST_PAAS_MEMORY_LIMIT";

    /// <summary><c>HOST_PAAS_TYPE</c>.</summary>
    public const string HostPaasType = "HOST_PAAS_TYPE";

    /// <summary><c>HOST_TAGS</c>.</summary>
    public const string HostTags = "HOST_TAGS";

    /// <summary><c>HOST_TECHNOLOGY</c>.</summary>
    public const string HostTechnology = "HOST_TECHNOLOGY";

    /// <summary><c>HTTP_MONITOR_NAME</c>.</summary>
    public const string HttpMonitorName = "HTTP_MONITOR_NAME";

    /// <summary><c>HTTP_MONITOR_TAGS</c>.</summary>
    public const string HttpMonitorTags = "HTTP_MONITOR_TAGS";

    /// <summary><c>KUBERNETES_CLUSTER_NAME</c>.</summary>
    public const string KubernetesClusterName = "KUBERNETES_CLUSTER_NAME";

    /// <summary><c>KUBERNETES_NODE_NAME</c>.</summary>
    public const string KubernetesNodeName = "KUBERNETES_NODE_NAME";

    /// <summary><c>MOBILE_APPLICATION_NAME</c>.</summary>
    public const string MobileApplicationName = "MOBILE_APPLICATION_NAME";

    /// <summary><c>MOBILE_APPLICATION_PLATFORM</c>.</summary>
    public const string MobileApplicationPlatform = "MOBILE_APPLICATION_PLATFORM";

    /// <summary><c>MOBILE_APPLICATION_TAGS</c>.</summary>
    public const string MobileApplicationTags = "MOBILE_APPLICATION_TAGS";

    /// <summary><c>NAME_OF_COMPUTE_NODE</c>.</summary>
    public const string NameOfComputeNode = "NAME_OF_COMPUTE_NODE";

    /// <summary><c>OPENSTACK_ACCOUNT_NAME</c>.</summary>
    public const string OpenstackAccountName = "OPENSTACK_ACCOUNT_NAME";

    /// <summary><c>OPENSTACK_ACCOUNT_PROJECT_NAME</c>.</summary>
    public const string OpenstackAccountProjectName = "OPENSTACK_ACCOUNT_PROJECT_NAME";

    /// <summary><c>OPENSTACK_AVAILABILITY_ZONE_NAME</c>.</summary>
    public const string OpenstackAvailabilityZoneName = "OPENSTACK_AVAILABILITY_ZONE_NAME";

    /// <summary><c>OPENSTACK_PROJECT_NAME</c>.</summary>
    public const string OpenstackProjectName = "OPENSTACK_PROJECT_NAME";

    /// <summary><c>OPENSTACK_REGION_NAME</c>.</summary>
    public const string OpenstackRegionName = "OPENSTACK_REGION_NAME";

    /// <summary><c>OPENSTACK_VM_INSTANCE_TYPE</c>.</summary>
    public const string OpenstackVmInstanceType = "OPENSTACK_VM_INSTANCE_TYPE";

    /// <summary><c>OPENSTACK_VM_NAME</c>.</summary>
    public const string OpenstackVmName = "OPENSTACK_VM_NAME";

    /// <summary><c>OPENSTACK_VM_SECURITY_GROUP</c>.</summary>
    public const string OpenstackVmSecurityGroup = "OPENSTACK_VM_SECURITY_GROUP";

    /// <summary><c>PROCESS_GROUP_AZURE_HOST_NAME</c>.</summary>
    public const string ProcessGroupAzureHostName = "PROCESS_GROUP_AZURE_HOST_NAME";

    /// <summary><c>PROCESS_GROUP_AZURE_SITE_NAME</c>.</summary>
    public const string ProcessGroupAzureSiteName = "PROCESS_GROUP_AZURE_SITE_NAME";

    /// <summary><c>PROCESS_GROUP_CUSTOM_METADATA</c>.</summary>
    public const string ProcessGroupCustomMetadata = "PROCESS_GROUP_CUSTOM_METADATA";

    /// <summary><c>PROCESS_GROUP_DETECTED_NAME</c>.</summary>
    public const string ProcessGroupDetectedName = "PROCESS_GROUP_DETECTED_NAME";

    /// <summary><c>PROCESS_GROUP_ID</c>.</summary>
    public const string ProcessGroupId = "PROCESS_GROUP_ID";

    /// <summary><c>PROCESS_GROUP_LISTEN_PORT</c>.</summary>
    public const string ProcessGroupListenPort = "PROCESS_GROUP_LISTEN_PORT";

    /// <summary><c>PROCESS_GROUP_NAME</c>.</summary>
    public const string ProcessGroupName = "PROCESS_GROUP_NAME";

    /// <summary><c>PROCESS_GROUP_PREDEFINED_METADATA</c>.</summary>
    public const string ProcessGroupPredefinedMetadata = "PROCESS_GROUP_PREDEFINED_METADATA";

    /// <summary><c>PROCESS_GROUP_TAGS</c>.</summary>
    public const string ProcessGroupTags = "PROCESS_GROUP_TAGS";

    /// <summary><c>PROCESS_GROUP_TECHNOLOGY</c>.</summary>
    public const string ProcessGroupTechnology = "PROCESS_GROUP_TECHNOLOGY";

    /// <summary><c>PROCESS_GROUP_TECHNOLOGY_EDITION</c>.</summary>
    public const string ProcessGroupTechnologyEdition = "PROCESS_GROUP_TECHNOLOGY_EDITION";

    /// <summary><c>PROCESS_GROUP_TECHNOLOGY_VERSION</c>.</summary>
    public const string ProcessGroupTechnologyVersion = "PROCESS_GROUP_TECHNOLOGY_VERSION";

    /// <summary><c>QUEUE_NAME</c>.</summary>
    public const string QueueName = "QUEUE_NAME";

    /// <summary><c>QUEUE_TECHNOLOGY</c>.</summary>
    public const string QueueTechnology = "QUEUE_TECHNOLOGY";

    /// <summary><c>QUEUE_VENDOR</c>.</summary>
    public const string QueueVendor = "QUEUE_VENDOR";

    /// <summary><c>SERVICE_AKKA_ACTOR_SYSTEM</c>.</summary>
    public const string ServiceAkkaActorSystem = "SERVICE_AKKA_ACTOR_SYSTEM";

    /// <summary><c>SERVICE_CTG_SERVICE_NAME</c>.</summary>
    public const string ServiceCtgServiceName = "SERVICE_CTG_SERVICE_NAME";

    /// <summary><c>SERVICE_DATABASE_HOST_NAME</c>.</summary>
    public const string ServiceDatabaseHostName = "SERVICE_DATABASE_HOST_NAME";

    /// <summary><c>SERVICE_DATABASE_NAME</c>.</summary>
    public const string ServiceDatabaseName = "SERVICE_DATABASE_NAME";

    /// <summary><c>SERVICE_DATABASE_TOPOLOGY</c>.</summary>
    public const string ServiceDatabaseTopology = "SERVICE_DATABASE_TOPOLOGY";

    /// <summary><c>SERVICE_DATABASE_VENDOR</c>.</summary>
    public const string ServiceDatabaseVendor = "SERVICE_DATABASE_VENDOR";

    /// <summary><c>SERVICE_DETECTED_NAME</c>.</summary>
    public const string ServiceDetectedName = "SERVICE_DETECTED_NAME";

    /// <summary><c>SERVICE_ESB_APPLICATION_NAME</c>.</summary>
    public const string ServiceEsbApplicationName = "SERVICE_ESB_APPLICATION_NAME";

    /// <summary><c>SERVICE_IBM_CTG_GATEWAY_URL</c>.</summary>
    public const string ServiceIbmCtgGatewayUrl = "SERVICE_IBM_CTG_GATEWAY_URL";

    /// <summary><c>SERVICE_IIB_APPLICATION_NAME</c>.</summary>
    public const string ServiceIibApplicationName = "SERVICE_IIB_APPLICATION_NAME";

    /// <summary><c>SERVICE_MESSAGING_LISTENER_CLASS_NAME</c>.</summary>
    public const string ServiceMessagingListenerClassName = "SERVICE_MESSAGING_LISTENER_CLASS_NAME";

    /// <summary><c>SERVICE_NAME</c>.</summary>
    public const string ServiceName = "SERVICE_NAME";

    /// <summary><c>SERVICE_PORT</c>.</summary>
    public const string ServicePort = "SERVICE_PORT";

    /// <summary><c>SERVICE_PUBLIC_DOMAIN_NAME</c>.</summary>
    public const string ServicePublicDomainName = "SERVICE_PUBLIC_DOMAIN_NAME";

    /// <summary><c>SERVICE_REMOTE_ENDPOINT</c>.</summary>
    public const string ServiceRemoteEndpoint = "SERVICE_REMOTE_ENDPOINT";

    /// <summary><c>SERVICE_REMOTE_SERVICE_NAME</c>.</summary>
    public const string ServiceRemoteServiceName = "SERVICE_REMOTE_SERVICE_NAME";

    /// <summary><c>SERVICE_TAGS</c>.</summary>
    public const string ServiceTags = "SERVICE_TAGS";

    /// <summary><c>SERVICE_TECHNOLOGY</c>.</summary>
    public const string ServiceTechnology = "SERVICE_TECHNOLOGY";

    /// <summary><c>SERVICE_TECHNOLOGY_EDITION</c>.</summary>
    public const string ServiceTechnologyEdition = "SERVICE_TECHNOLOGY_EDITION";

    /// <summary><c>SERVICE_TECHNOLOGY_VERSION</c>.</summary>
    public const string ServiceTechnologyVersion = "SERVICE_TECHNOLOGY_VERSION";

    /// <summary><c>SERVICE_TOPOLOGY</c>.</summary>
    public const string ServiceTopology = "SERVICE_TOPOLOGY";

    /// <summary><c>SERVICE_TYPE</c>.</summary>
    public const string ServiceType = "SERVICE_TYPE";

    /// <summary><c>SERVICE_WEB_APPLICATION_ID</c>.</summary>
    public const string ServiceWebApplicationId = "SERVICE_WEB_APPLICATION_ID";

    /// <summary><c>SERVICE_WEB_CONTEXT_ROOT</c>.</summary>
    public const string ServiceWebContextRoot = "SERVICE_WEB_CONTEXT_ROOT";

    /// <summary><c>SERVICE_WEB_SERVER_ENDPOINT</c>.</summary>
    public const string ServiceWebServerEndpoint = "SERVICE_WEB_SERVER_ENDPOINT";

    /// <summary><c>SERVICE_WEB_SERVER_NAME</c>.</summary>
    public const string ServiceWebServerName = "SERVICE_WEB_SERVER_NAME";

    /// <summary><c>SERVICE_WEB_SERVICE_NAME</c>.</summary>
    public const string ServiceWebServiceName = "SERVICE_WEB_SERVICE_NAME";

    /// <summary><c>SERVICE_WEB_SERVICE_NAMESPACE</c>.</summary>
    public const string ServiceWebServiceNamespace = "SERVICE_WEB_SERVICE_NAMESPACE";

    /// <summary><c>VMWARE_DATACENTER_NAME</c>.</summary>
    public const string VmwareDatacenterName = "VMWARE_DATACENTER_NAME";

    /// <summary><c>VMWARE_VM_NAME</c>.</summary>
    public const string VmwareVmName = "VMWARE_VM_NAME";

    /// <summary><c>WEB_APPLICATION_NAME</c>.</summary>
    public const string WebApplicationName = "WEB_APPLICATION_NAME";

    /// <summary><c>WEB_APPLICATION_NAME_PATTERN</c>.</summary>
    public const string WebApplicationNamePattern = "WEB_APPLICATION_NAME_PATTERN";

    /// <summary><c>WEB_APPLICATION_TAGS</c>.</summary>
    public const string WebApplicationTags = "WEB_APPLICATION_TAGS";

    /// <summary><c>WEB_APPLICATION_TYPE</c>.</summary>
    public const string WebApplicationType = "WEB_APPLICATION_TYPE";
}

/// <summary>Values of the <c>ConditionKeyType</c> enumeration.</summary>
public static class ConditionKeyTypeValues
{
    /// <summary><c>PROCESS_CUSTOM_METADATA_KEY</c>.</summary>
    public const string ProcessCustomMetadataKey = "PROCESS_CUSTOM_METADATA_KEY";

    /// <summary><c>HOST_CUSTOM_METADATA_KEY</c>.</summary>
    public const string HostCustomMetadataKey = "HOST_CUSTOM_METADATA_KEY";

    /// <summary><c>PROCESS_PREDEFINED_METADATA_KEY</c>.</summary>
    public const string ProcessPredefinedMetadataKey = "PROCESS_PREDEFINED_METADATA_KEY";

    /// <summary><c>STRING</c>.</summary>
    public const string StringType = "STRING";

    /// <summary><c>STATIC</c>.</summary>
    public const string Static = "STATIC";
}

/// <summary>Values of the <c>DisabledReason</c> enumeration.</summary>
public static class DisabledReasonValues
{
    /// <summary><c>METRIC_DEFINITION_INCONSISTENCY</c>.</summary>
    public const string MetricDefinitionInconsistency = "METRIC_DEFINITION_INCONSISTENCY";

    /// <summary><c>NONE</c>.</summary>
    public const string None = "NONE";

    /// <summary><c>TOO_MANY_DIMS</c>.</summary>
    public const string TooManyDims = "TOO_MANY_DIMS";

    /// <summary><c>TOPX_FORCIBLY_DEACTIVATED</c>.</summary>
    public const string TopxForciblyDeactivated = "TOPX_FORCIBLY_DEACTIVATED";
}

/// <summary>Values of the <c>EffectiveSetting</c> enumeration.</summary>
public static class EffectiveSettingValues
{
    /// <summary><c>ENABLED</c>.</summary>
    public const string Enabled = "ENABLED";

    /// <summary><c>DISABLED</c>.</summary>
    public const string Disabled = "DISABLED";
}

/// <summary>Values of the <c>ExtensionStateEnum</c> enumeration.</summary>
public static class ExtensionStateValues
{
    /// <summary><c>ERROR_AUTH</c>.</summary>
    public const string ErrorAuth = "ERROR_AUTH";

    /// <summary><c>ERROR_COMMUNICATION_FAILURE</c>.</summary>
    public const string ErrorCommunicationFailure = "ERROR_COMMUNICATION_FAILURE";

    /// <summary><c>ERROR_CONFIG</c>.</summary>
    public const string ErrorConfig = "ERROR_CONFIG";

    /// <summary><c>ERROR_TIMEOUT</c>.</summary>
    public const string ErrorTimeout = "ERROR_TIMEOUT";

    /// <summary><c>ERROR_UNKNOWN</c>.</summary>
    public const string ErrorUnknown = "ERROR_UNKNOWN";

    /// <summary><c>INCOMPATIBLE</c>.</summary>
    public const string Incompatible = "INCOMPATIBLE";

    /// <summary><c>LIMIT_REACHED</c>.</summary>
    public const string LimitReached = "LIMIT_REACHED";

    /// <summary><c>NOTHING_TO_REPORT</c>.</summary>
    public const string NothingToReport = "NOTHING_TO_REPORT";

    /// <summary><c>OK</c>.</summary>
    public const string Ok = "OK";

    /// <summary><c>STATE_TYPE_UNKNOWN</c>.</summary>
    public const string StateTypeUnknown = "STATE_TYPE_UNKNOWN";

    /// <summary><c>UNINITIALIZED</c>.</summary>
    public const string Uninitialized = "UNINITIALIZED";

    /// <summary><c>UNSUPPORTED</c>.</summary>
    public const string Unsupported = "UNSUPPORTED";

    /// <summary><c>WAITING_FOR_STATE</c>.</summary>
    public const string WaitingForState = "WAITING_FOR_STATE";
}

/// <summary>Values of the <c>ExtensionType</c> enumeration.</summary>
public static class ExtensionTypeValues
{
    /// <summary><c>ACTIVEGATE</c>.</summary>
    public const string Activegate = "ACTIVEGATE";

    /// <summary><c>CODEMODULE</c>.</summary>
    public const string Codemodule = "CODEMODULE";

    /// <summary><c>JMX</c>.</summary>
    public const string Jmx = "JMX";

    /// <summary><c>ONEAGENT</c>.</summary>
    public const string Oneagent = "ONEAGENT";

    /// <summary><c>PMI</c>.</summary>
    public const string Pmi = "PMI";

    /// <summary><c>UNKNOWN</c>.</summary>
    public const string Unknown = "UNKNOWN";
}

/// <summary>Values of the <c>Method</c> enumeration.</summary>
public static class AvailabilityMonitoringMethodValues
{
    /// <summary><c>OFF</c>.</summary>
    public const string Off = "OFF";

    /// <summary><c>MINIMUM_THRESHOLD</c>.</summary>
    public const string MinimumThreshold = "MINIMUM_THRESHOLD";

    /// <summary><c>PROCESS_IMPACT</c>.</summary>
    public const string ProcessImpact = "PROCESS_IMPACT";
}

/// <summary>Values of the <c>MetricEventAlertingScopeFilterType</c> enumeration.</summary>
public static class MetricEventAlertingScopeFilterTypeValues
{
    /// <summary><c>ENTITY_ID</c>.</summary>
    public const string EntityId = "ENTITY_ID";

    /// <summary><c>MANAGEMENT_ZONE</c>.</summary>
    public const string ManagementZone = "MANAGEMENT_ZONE";

    /// <summary><c>TAG</c>.</summary>
    public const string Tag = "TAG";

    /// <summary><c>NAME</c>.</summary>
    public const string Name = "NAME";

    /// <summary><c>CUSTOM_DEVICE_GROUP_NAME</c>.</summary>
    public const string CustomDeviceGroupName = "CUSTOM_DEVICE_GROUP_NAME";

    /// <summary><c>HOST_GROUP_NAME</c>.</summary>
    public const string HostGroupName = "HOST_GROUP_NAME";

    /// <summary><c>HOST_NAME</c>.</summary>
    public const string HostName = "HOST_NAME";

    /// <summary><c>PROCESS_GROUP_ID</c>.</summary>
    public const string ProcessGroupId = "PROCESS_GROUP_ID";

    /// <summary><c>PROCESS_GROUP_NAME</c>.</summary>
    public const string ProcessGroupName = "PROCESS_GROUP_NAME";
}

/// <summary>Values of the <c>MetricEventDimensionsFilterType</c> enumeration.</summary>
public static class MetricEventDimensionsFilterTypeValues
{
    /// <summary><c>ENTITY</c>.</summary>
    public const string Entity = "ENTITY";

    /// <summary><c>STRING</c>.</summary>
    public const string StringType = "STRING";
}

/// <summary>Values of the <c>MetricEventMonitoringStrategyType</c> enumeration.</summary>
public static class MetricEventMonitoringStrategyTypeValues
{
    /// <summary><c>STATIC_THRESHOLD</c>.</summary>
    public const string StaticThreshold = "STATIC_THRESHOLD";

    /// <summary><c>AUTO_ADAPTIVE_BASELINE</c>.</summary>
    public const string AutoAdaptiveBaseline = "AUTO_ADAPTIVE_BASELINE";
}

/// <summary>Values of the <c>MonitoringMode</c> enumeration.</summary>
public static class MonitoringModeValues
{
    /// <summary><c>CLOUD_INFRASTRUCTURE</c>.</summary>
    public const string CloudInfrastructure = "CLOUD_INFRASTRUCTURE";

    /// <summary><c>FULL_STACK</c>.</summary>
    public const string FullStack = "FULL_STACK";
}

/// <summary>Values of the <c>NotificationType</c> enumeration.</summary>
public static class NotificationConfigTypeValues
{
    /// <summary><c>EMAIL</c>.</summary>
    public const string Email = "EMAIL";

    /// <summary><c>PAGER_DUTY</c>.</summary>
    public const string PagerDuty = "PAGER_DUTY";

    /// <summary><c>WEBHOOK</c>.</summary>
    public const string Webhook = "WEBHOOK";

    /// <summary><c>SLACK</c>.</summary>
    public const string Slack = "SLACK";

    /// <summary><c>HIPCHAT</c>.</summary>
    public const string Hipchat = "HIPCHAT";

    /// <summary><c>VICTOROPS</c>.</summary>
    public const string Victorops = "VICTOROPS";

    /// <summary><c>SERVICE_NOW</c>.</summary>
    public const string ServiceNow = "SERVICE_NOW";

    /// <summary><c>XMATTERS</c>.</summary>
    public const string Xmatters = "XMATTERS";

    /// <summary><c>ANSIBLETOWER</c>.</summary>
    public const string Ansibletower = "ANSIBLETOWER";

    /// <summary><c>OPS_GENIE</c>.</summary>
    public const string OpsGenie = "OPS_GENIE";

    /// <summary><c>JIRA</c>.</summary>
    public const string Jira = "JIRA";

    /// <summary><c>TRELLO</c>.</summary>
    public const string Trello = "TRELLO";
}

/// <summary>Values of the <c>PropagationType</c> enumeration.</summary>
public static class PropagationTypeValues
{
    /// <summary><c>SERVICE_TO_PROCESS_GROUP_LIKE</c>.</summary>
    public const string ServiceToProcessGroupLike = "SERVICE_TO_PROCESS_GROUP_LIKE";

    /// <summary><c>SERVICE_TO_HOST_LIKE</c>.</summary>
    public const string ServiceToHostLike = "SERVICE_TO_HOST_LIKE";

    /// <summary><c>PROCESS_GROUP_TO_HOST</c>.</summary>
    public const string ProcessGroupToHost = "PROCESS_GROUP_TO_HOST";

    /// <summary><c>PROCESS_GROUP_TO_SERVICE</c>.</summary>
    public const string ProcessGroupToService = "PROCESS_GROUP_TO_SERVICE";

    /// <summary><c>HOST_TO_PROCESS_GROUP_INSTANCE</c>.</summary>
    public const string HostToProcessGroupInstance = "HOST_TO_PROCESS_GROUP_INSTANCE";

    /// <summary><c>AZURE_TO_PG</c>.</summary>
    public const string AzureToPg = "AZURE_TO_PG";

    /// <summary><c>AZURE_TO_SERVICE</c>.</summary>
    public const string AzureToService = "AZURE_TO_SERVICE";
}

/// <summary>Values of the <c>RuleType</c> enumeration.</summary>
public static class AutoTagRuleTypeValues
{
    /// <summary><c>APPLICATION</c>.</summary>
    public const string Application = "APPLICATION";

    /// <summary><c>AWS_APPLICATION_LOAD_BALANCER</c>.</summary>
    public const string AwsApplicationLoadBalancer = "AWS_APPLICATION_LOAD_BALANCER";

    /// <summary><c>AWS_CLASSIC_LOAD_BALANCER</c>.</summary>
    public const string AwsClassicLoadBalancer = "AWS_CLASSIC_LOAD_BALANCER";

    /// <summary><c>AWS_NETWORK_LOAD_BALANCER</c>.</summary>
    public const string AwsNetworkLoadBalancer = "AWS_NETWORK_LOAD_BALANCER";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE</c>.</summary>
    public const string AwsRelationalDatabaseService = "AWS_RELATIONAL_DATABASE_SERVICE";

    /// <summary><c>AZURE</c>.</summary>
    public const string Azure = "AZURE";

    /// <summary><c>CUSTOM_APPLICATION</c>.</summary>
    public const string CustomApplication = "CUSTOM_APPLICATION";

    /// <summary><c>CUSTOM_DEVICE</c>.</summary>
    public const string CustomDevice = "CUSTOM_DEVICE";

    /// <summary><c>DCRUM_APPLICATION</c>.</summary>
    public const string DcrumApplication = "DCRUM_APPLICATION";

    /// <summary><c>ESXI_HOST</c>.</summary>
    public const string EsxiHost = "ESXI_HOST";

    /// <summary><c>EXTERNAL_SYNTHETIC_TEST</c>.</summary>
    public const string ExternalSyntheticTest = "EXTERNAL_SYNTHETIC_TEST";

    /// <summary><c>HOST</c>.</summary>
    public const string Host = "HOST";

    /// <summary><c>HTTP_CHECK</c>.</summary>
    public const string HttpCheck = "HTTP_CHECK";

    /// <summary><c>MOBILE_APPLICATION</c>.</summary>
    public const string MobileApplication = "MOBILE_APPLICATION";

    /// <summary><c>PROCESS_GROUP</c>.</summary>
    public const string ProcessGroup = "PROCESS_GROUP";

    /// <summary><c>SERVICE</c>.</summary>
    public const string Service = "SERVICE";

    /// <summary><c>SYNTHETIC_TEST</c>.</summary>
    public const string SyntheticTest = "SYNTHETIC_TEST";

    /// <summary><c>WEB_APPLICATION</c>.</summary>
    public const string WebApplication = "WEB_APPLICATION";

    /// <summary><c>WEB_APPLICATION_NAME</c>.</summary>
    public const string WebApplicationName = "WEB_APPLICATION_NAME";
}

/// <summary>Values of the <c>SettingScope</c> enumeration.</summary>
public static class SettingScopeValues
{
    /// <summary><c>ENVIRONMENT</c>.</summary>
    public const string Environment = "ENVIRONMENT";

    /// <summary><c>HOST</c>.</summary>
    public const string Host = "HOST";
}

/// <summary>Values of the <c>Severity</c> enumeration.</summary>
public static class MetricEventSeverityValues
{
    /// <summary><c>AVAILABILITY</c>.</summary>
    public const string Availability = "AVAILABILITY";

    /// <summary><c>CUSTOM_ALERT</c>.</summary>
    public const string CustomAlert = "CUSTOM_ALERT";

    /// <summary><c>ERROR</c>.</summary>
    public const string Error = "ERROR";

    /// <summary><c>INFO</c>.</summary>
    public const string Info = "INFO";

    /// <summary><c>PERFORMANCE</c>.</summary>
    public const string Performance = "PERFORMANCE";

    /// <summary><c>RESOURCE_CONTENTION</c>.</summary>
    public const string ResourceContention = "RESOURCE_CONTENTION";
}

/// <summary>Values of the <c>SeverityLevel</c> enumeration.</summary>
public static class SeverityLevelValues
{
    /// <summary><c>AVAILABILITY</c>.</summary>
    public const string Availability = "AVAILABILITY";

    /// <summary><c>CUSTOM_ALERT</c>.</summary>
    public const string CustomAlert = "CUSTOM_ALERT";

    /// <summary><c>ERROR</c>.</summary>
    public const string Error = "ERROR";

    /// <summary><c>MONITORING_UNAVAILABLE</c>.</summary>
    public const string MonitoringUnavailable = "MONITORING_UNAVAILABLE";

    /// <summary><c>PERFORMANCE</c>.</summary>
    public const string Performance = "PERFORMANCE";

    /// <summary><c>RESOURCE_CONTENTION</c>.</summary>
    public const string ResourceContention = "RESOURCE_CONTENTION";
}

/// <summary>Values of the <c>StringComparisonOperator</c> enumeration.</summary>
public static class StringComparisonOperatorValues
{
    /// <summary><c>BEGINS_WITH</c>.</summary>
    public const string BeginsWith = "BEGINS_WITH";

    /// <summary><c>CONTAINS</c>.</summary>
    public const string Contains = "CONTAINS";

    /// <summary><c>CONTAINS_REGEX</c>.</summary>
    public const string ContainsRegex = "CONTAINS_REGEX";

    /// <summary><c>ENDS_WITH</c>.</summary>
    public const string EndsWith = "ENDS_WITH";

    /// <summary><c>EQUALS</c>.</summary>
    public const string EqualTo = "EQUALS";
}

/// <summary>Values of the <c>TagCombination</c> enumeration.</summary>
public static class TagCombinationValues
{
    /// <summary><c>AND</c>.</summary>
    public const string And = "AND";

    /// <summary><c>OR</c>.</summary>
    public const string Or = "OR";
}

/// <summary>Values of the <c>TagContext</c> enumeration.</summary>
public static class TagContextValues
{
    /// <summary><c>AWS</c>.</summary>
    public const string Aws = "AWS";

    /// <summary><c>AWS_GENERIC</c>.</summary>
    public const string AwsGeneric = "AWS_GENERIC";

    /// <summary><c>AZURE</c>.</summary>
    public const string Azure = "AZURE";

    /// <summary><c>CLOUD_FOUNDRY</c>.</summary>
    public const string CloudFoundry = "CLOUD_FOUNDRY";

    /// <summary><c>CONTEXTLESS</c>.</summary>
    public const string Contextless = "CONTEXTLESS";

    /// <summary><c>ENVIRONMENT</c>.</summary>
    public const string Environment = "ENVIRONMENT";

    /// <summary><c>GOOGLE_CLOUD</c>.</summary>
    public const string GoogleCloud = "GOOGLE_CLOUD";

    /// <summary><c>KUBERNETES</c>.</summary>
    public const string Kubernetes = "KUBERNETES";
}

/// <summary>Values of the <c>TagFilterIncludeMode</c> enumeration.</summary>
public static class TagFilterIncludeModeValues
{
    /// <summary><c>INCLUDE_ALL</c>.</summary>
    public const string IncludeAll = "INCLUDE_ALL";

    /// <summary><c>INCLUDE_ANY</c>.</summary>
    public const string IncludeAny = "INCLUDE_ANY";

    /// <summary><c>NONE</c>.</summary>
    public const string None = "NONE";
}

/// <summary>Values of the <c>TechnologyType</c> enumeration.</summary>
public static class TechnologyTypeValues
{
    /// <summary><c>AIX_KERNEL_EXT</c>.</summary>
    public const string AixKernelExt = "AIX_KERNEL_EXT";

    /// <summary><c>APACHE</c>.</summary>
    public const string Apache = "APACHE";

    /// <summary><c>CIM_V2</c>.</summary>
    public const string CimV2 = "CIM_V2";

    /// <summary><c>DOCKER</c>.</summary>
    public const string Docker = "DOCKER";

    /// <summary><c>DOCKER_WIN</c>.</summary>
    public const string DockerWin = "DOCKER_WIN";

    /// <summary><c>DOT_NET</c>.</summary>
    public const string DotNet = "DOT_NET";

    /// <summary><c>DOT_NET_CORE</c>.</summary>
    public const string DotNetCore = "DOT_NET_CORE";

    /// <summary><c>EXTENSIONS</c>.</summary>
    public const string Extensions = "EXTENSIONS";

    /// <summary><c>EXTENSIONS_DS_GENERIC</c>.</summary>
    public const string ExtensionsDsGeneric = "EXTENSIONS_DS_GENERIC";

    /// <summary><c>EXTENSIONS_STATSD</c>.</summary>
    public const string ExtensionsStatsd = "EXTENSIONS_STATSD";

    /// <summary><c>GARDEN</c>.</summary>
    public const string Garden = "GARDEN";

    /// <summary><c>GO</c>.</summary>
    public const string Go = "GO";

    /// <summary><c>GO_STATIC</c>.</summary>
    public const string GoStatic = "GO_STATIC";

    /// <summary><c>IBM_INTEGRATION_BUS</c>.</summary>
    public const string IbmIntegrationBus = "IBM_INTEGRATION_BUS";

    /// <summary><c>IIS</c>.</summary>
    public const string Iis = "IIS";

    /// <summary><c>JAVA</c>.</summary>
    public const string Java = "JAVA";

    /// <summary><c>LOG_ANALYTICS</c>.</summary>
    public const string LogAnalytics = "LOG_ANALYTICS";

    /// <summary><c>NETTRACER</c>.</summary>
    public const string Nettracer = "NETTRACER";

    /// <summary><c>NETWORK</c>.</summary>
    public const string Network = "NETWORK";

    /// <summary><c>NGINX</c>.</summary>
    public const string Nginx = "NGINX";

    /// <summary><c>NODE_JS</c>.</summary>
    public const string NodeJs = "NODE_JS";

    /// <summary><c>OPENTRACINGNATIVE</c>.</summary>
    public const string Opentracingnative = "OPENTRACINGNATIVE";

    /// <summary><c>PHP</c>.</summary>
    public const string Php = "PHP";

    /// <summary><c>PHP_80_EA</c>.</summary>
    public const string Php80Ea = "PHP_80_EA";

    /// <summary><c>PHP_CGI</c>.</summary>
    public const string PhpCgi = "PHP_CGI";

    /// <summary><c>PHP_CLI</c>.</summary>
    public const string PhpCli = "PHP_CLI";

    /// <summary><c>PHP_WIN</c>.</summary>
    public const string PhpWin = "PHP_WIN";

    /// <summary><c>PROCESS</c>.</summary>
    public const string Process = "PROCESS";

    /// <summary><c>RUBY</c>.</summary>
    public const string Ruby = "RUBY";

    /// <summary><c>SDK</c>.</summary>
    public const string Sdk = "SDK";

    /// <summary><c>VARNISH</c>.</summary>
    public const string Varnish = "VARNISH";

    /// <summary><c>Z_OS</c>.</summary>
    public const string ZOs = "Z_OS";
}

/// <summary>Values of the <c>TileType</c> enumeration.</summary>
public static class TileTypeValues
{
    /// <summary><c>APPLICATION</c>.</summary>
    public const string Application = "APPLICATION";

    /// <summary><c>APPLICATIONS</c>.</summary>
    public const string Applications = "APPLICATIONS";

    /// <summary><c>APPLICATIONS_MOST_ACTIVE</c>.</summary>
    public const string ApplicationsMostActive = "APPLICATIONS_MOST_ACTIVE";

    /// <summary><c>APPLICATION_METHOD</c>.</summary>
    public const string ApplicationMethod = "APPLICATION_METHOD";

    /// <summary><c>APPLICATION_WORLDMAP</c>.</summary>
    public const string ApplicationWorldmap = "APPLICATION_WORLDMAP";

    /// <summary><c>AWS</c>.</summary>
    public const string Aws = "AWS";

    /// <summary><c>BOUNCE_RATE</c>.</summary>
    public const string BounceRate = "BOUNCE_RATE";

    /// <summary><c>CUSTOM_APPLICATION</c>.</summary>
    public const string CustomApplication = "CUSTOM_APPLICATION";

    /// <summary><c>CUSTOM_CHARTING</c>.</summary>
    public const string CustomCharting = "CUSTOM_CHARTING";

    /// <summary><c>DATABASE</c>.</summary>
    public const string Database = "DATABASE";

    /// <summary><c>DATABASES_OVERVIEW</c>.</summary>
    public const string DatabasesOverview = "DATABASES_OVERVIEW";

    /// <summary><c>DATA_EXPLORER</c>.</summary>
    public const string DataExplorer = "DATA_EXPLORER";

    /// <summary><c>DCRUM_SERVICES</c>.</summary>
    public const string DcrumServices = "DCRUM_SERVICES";

    /// <summary><c>DEM_KEY_USER_ACTION</c>.</summary>
    public const string DemKeyUserAction = "DEM_KEY_USER_ACTION";

    /// <summary><c>DEVICE_APPLICATION_METHOD</c>.</summary>
    public const string DeviceApplicationMethod = "DEVICE_APPLICATION_METHOD";

    /// <summary><c>DOCKER</c>.</summary>
    public const string Docker = "DOCKER";

    /// <summary><c>DTAQL</c>.</summary>
    public const string Dtaql = "DTAQL";

    /// <summary><c>HEADER</c>.</summary>
    public const string Header = "HEADER";

    /// <summary><c>HOST</c>.</summary>
    public const string Host = "HOST";

    /// <summary><c>HOSTS</c>.</summary>
    public const string Hosts = "HOSTS";

    /// <summary><c>IMAGE</c>.</summary>
    public const string Image = "IMAGE";

    /// <summary><c>LOG_ANALYTICS</c>.</summary>
    public const string LogAnalytics = "LOG_ANALYTICS";

    /// <summary><c>MARKDOWN</c>.</summary>
    public const string Markdown = "MARKDOWN";

    /// <summary><c>MOBILE_APPLICATION</c>.</summary>
    public const string MobileApplication = "MOBILE_APPLICATION";

    /// <summary><c>NETWORK</c>.</summary>
    public const string Network = "NETWORK";

    /// <summary><c>NETWORK_MEDIUM</c>.</summary>
    public const string NetworkMedium = "NETWORK_MEDIUM";

    /// <summary><c>OPENSTACK</c>.</summary>
    public const string Openstack = "OPENSTACK";

    /// <summary><c>OPENSTACK_AV_ZONE</c>.</summary>
    public const string OpenstackAvZone = "OPENSTACK_AV_ZONE";

    /// <summary><c>OPENSTACK_PROJECT</c>.</summary>
    public const string OpenstackProject = "OPENSTACK_PROJECT";

    /// <summary><c>OPEN_PROBLEMS</c>.</summary>
    public const string OpenProblems = "OPEN_PROBLEMS";

    /// <summary><c>PROCESS_GROUPS_ONE</c>.</summary>
    public const string ProcessGroupsOne = "PROCESS_GROUPS_ONE";

    /// <summary><c>PURE_MODEL</c>.</summary>
    public const string PureModel = "PURE_MODEL";

    /// <summary><c>RESOURCES</c>.</summary>
    public const string Resources = "RESOURCES";

    /// <summary><c>SCALABLE_LIST</c>.</summary>
    public const string ScalableList = "SCALABLE_LIST";

    /// <summary><c>SERVICES</c>.</summary>
    public const string Services = "SERVICES";

    /// <summary><c>SERVICE_VERSATILE</c>.</summary>
    public const string ServiceVersatile = "SERVICE_VERSATILE";

    /// <summary><c>SESSION_METRICS</c>.</summary>
    public const string SessionMetrics = "SESSION_METRICS";

    /// <summary><c>SLO</c>.</summary>
    public const string Slo = "SLO";

    /// <summary><c>SYNTHETIC_HTTP_MONITOR</c>.</summary>
    public const string SyntheticHttpMonitor = "SYNTHETIC_HTTP_MONITOR";

    /// <summary><c>SYNTHETIC_SINGLE_EXT_TEST</c>.</summary>
    public const string SyntheticSingleExtTest = "SYNTHETIC_SINGLE_EXT_TEST";

    /// <summary><c>SYNTHETIC_SINGLE_WEBCHECK</c>.</summary>
    public const string SyntheticSingleWebcheck = "SYNTHETIC_SINGLE_WEBCHECK";

    /// <summary><c>SYNTHETIC_TESTS</c>.</summary>
    public const string SyntheticTests = "SYNTHETIC_TESTS";

    /// <summary><c>THIRD_PARTY_MOST_ACTIVE</c>.</summary>
    public const string ThirdPartyMostActive = "THIRD_PARTY_MOST_ACTIVE";

    /// <summary><c>UEM_ACTIVE_SESSIONS</c>.</summary>
    public const string UemActiveSessions = "UEM_ACTIVE_SESSIONS";

    /// <summary><c>UEM_CONVERSIONS_OVERALL</c>.</summary>
    public const string UemConversionsOverall = "UEM_CONVERSIONS_OVERALL";

    /// <summary><c>UEM_CONVERSIONS_PER_GOAL</c>.</summary>
    public const string UemConversionsPerGoal = "UEM_CONVERSIONS_PER_GOAL";

    /// <summary><c>UEM_JSERRORS_OVERALL</c>.</summary>
    public const string UemJserrorsOverall = "UEM_JSERRORS_OVERALL";

    /// <summary><c>UEM_KEY_USER_ACTIONS</c>.</summary>
    public const string UemKeyUserActions = "UEM_KEY_USER_ACTIONS";

    /// <summary><c>USERS</c>.</summary>
    public const string Users = "USERS";

    /// <summary><c>VIRTUALIZATION</c>.</summary>
    public const string Virtualization = "VIRTUALIZATION";
}

/// <summary>Values of the <c>Unit</c> enumeration.</summary>
public static class MetricEventUnitValues
{
    /// <summary><c>BIT</c>.</summary>
    public const string Bit = "BIT";

    /// <summary><c>BIT_PER_HOUR</c>.</summary>
    public const string BitPerHour = "BIT_PER_HOUR";

    /// <summary><c>BIT_PER_MINUTE</c>.</summary>
    public const string BitPerMinute = "BIT_PER_MINUTE";

    /// <summary><c>BIT_PER_SECOND</c>.</summary>
    public const string BitPerSecond = "BIT_PER_SECOND";

    /// <summary><c>BYTE</c>.</summary>
    public const string Byte = "BYTE";

    /// <summary><c>BYTE_PER_HOUR</c>.</summary>
    public const string BytePerHour = "BYTE_PER_HOUR";

    /// <summary><c>BYTE_PER_MINUTE</c>.</summary>
    public const string BytePerMinute = "BYTE_PER_MINUTE";

    /// <summary><c>BYTE_PER_SECOND</c>.</summary>
    public const string BytePerSecond = "BYTE_PER_SECOND";

    /// <summary><c>CORES</c>.</summary>
    public const string Cores = "CORES";

    /// <summary><c>COUNT</c>.</summary>
    public const string Count = "COUNT";

    /// <summary><c>DAY</c>.</summary>
    public const string Day = "DAY";

    /// <summary><c>DECIBEL_MILLI_WATT</c>.</summary>
    public const string DecibelMilliWatt = "DECIBEL_MILLI_WATT";

    /// <summary><c>GIBI_BYTE</c>.</summary>
    public const string GibiByte = "GIBI_BYTE";

    /// <summary><c>GIGA</c>.</summary>
    public const string Giga = "GIGA";

    /// <summary><c>GIGA_BYTE</c>.</summary>
    public const string GigaByte = "GIGA_BYTE";

    /// <summary><c>HOUR</c>.</summary>
    public const string Hour = "HOUR";

    /// <summary><c>KIBI_BYTE</c>.</summary>
    public const string KibiByte = "KIBI_BYTE";

    /// <summary><c>KIBI_BYTE_PER_HOUR</c>.</summary>
    public const string KibiBytePerHour = "KIBI_BYTE_PER_HOUR";

    /// <summary><c>KIBI_BYTE_PER_MINUTE</c>.</summary>
    public const string KibiBytePerMinute = "KIBI_BYTE_PER_MINUTE";

    /// <summary><c>KIBI_BYTE_PER_SECOND</c>.</summary>
    public const string KibiBytePerSecond = "KIBI_BYTE_PER_SECOND";

    /// <summary><c>KILO</c>.</summary>
    public const string Kilo = "KILO";

    /// <summary><c>KILO_BYTE</c>.</summary>
    public const string KiloByte = "KILO_BYTE";

    /// <summary><c>KILO_BYTE_PER_HOUR</c>.</summary>
    public const string KiloBytePerHour = "KILO_BYTE_PER_HOUR";

    /// <summary><c>KILO_BYTE_PER_MINUTE</c>.</summary>
    public const string KiloBytePerMinute = "KILO_BYTE_PER_MINUTE";

    /// <summary><c>KILO_BYTE_PER_SECOND</c>.</summary>
    public const string KiloBytePerSecond = "KILO_BYTE_PER_SECOND";

    /// <summary><c>MEBI_BYTE</c>.</summary>
    public const string MebiByte = "MEBI_BYTE";

    /// <summary><c>MEBI_BYTE_PER_HOUR</c>.</summary>
    public const string MebiBytePerHour = "MEBI_BYTE_PER_HOUR";

    /// <summary><c>MEBI_BYTE_PER_MINUTE</c>.</summary>
    public const string MebiBytePerMinute = "MEBI_BYTE_PER_MINUTE";

    /// <summary><c>MEBI_BYTE_PER_SECOND</c>.</summary>
    public const string MebiBytePerSecond = "MEBI_BYTE_PER_SECOND";

    /// <summary><c>MEGA</c>.</summary>
    public const string Mega = "MEGA";

    /// <summary><c>MEGA_BYTE</c>.</summary>
    public const string MegaByte = "MEGA_BYTE";

    /// <summary><c>MEGA_BYTE_PER_HOUR</c>.</summary>
    public const string MegaBytePerHour = "MEGA_BYTE_PER_HOUR";

    /// <summary><c>MEGA_BYTE_PER_MINUTE</c>.</summary>
    public const string MegaBytePerMinute = "MEGA_BYTE_PER_MINUTE";

    /// <summary><c>MEGA_BYTE_PER_SECOND</c>.</summary>
    public const string MegaBytePerSecond = "MEGA_BYTE_PER_SECOND";

    /// <summary><c>MICRO_SECOND</c>.</summary>
    public const string MicroSecond = "MICRO_SECOND";

    /// <summary><c>MILLI_CORES</c>.</summary>
    public const string MilliCores = "MILLI_CORES";

    /// <summary><c>MILLI_SECOND</c>.</summary>
    public const string MilliSecond = "MILLI_SECOND";

    /// <summary><c>MILLI_SECOND_PER_MINUTE</c>.</summary>
    public const string MilliSecondPerMinute = "MILLI_SECOND_PER_MINUTE";

    /// <summary><c>MINUTE</c>.</summary>
    public const string Minute = "MINUTE";

    /// <summary><c>MONTH</c>.</summary>
    public const string Month = "MONTH";

    /// <summary><c>MSU</c>.</summary>
    public const string Msu = "MSU";

    /// <summary><c>NANO_SECOND</c>.</summary>
    public const string NanoSecond = "NANO_SECOND";

    /// <summary><c>NANO_SECOND_PER_MINUTE</c>.</summary>
    public const string NanoSecondPerMinute = "NANO_SECOND_PER_MINUTE";

    /// <summary><c>NOT_APPLICABLE</c>.</summary>
    public const string NotApplicable = "NOT_APPLICABLE";

    /// <summary><c>PERCENT</c>.</summary>
    public const string Percent = "PERCENT";

    /// <summary><c>PER_HOUR</c>.</summary>
    public const string PerHour = "PER_HOUR";

    /// <summary><c>PER_MINUTE</c>.</summary>
    public const string PerMinute = "PER_MINUTE";

    /// <summary><c>PER_SECOND</c>.</summary>
    public const string PerSecond = "PER_SECOND";

    /// <summary><c>PIXEL</c>.</summary>
    public const string Pixel = "PIXEL";

    /// <summary><c>PROMILLE</c>.</summary>
    public const string Promille = "PROMILLE";

    /// <summary><c>RATIO</c>.</summary>
    public const string Ratio = "RATIO";

    /// <summary><c>SECOND</c>.</summary>
    public const string Second = "SECOND";

    /// <summary><c>STATE</c>.</summary>
    public const string State = "STATE";

    /// <summary><c>UNSPECIFIED</c>.</summary>
    public const string Unspecified = "UNSPECIFIED";

    /// <summary><c>WEEK</c>.</summary>
    public const string Week = "WEEK";

    /// <summary><c>YEAR</c>.</summary>
    public const string Year = "YEAR";
}

/// <summary>Values of the <c>WarningReason</c> enumeration.</summary>
public static class WarningReasonValues
{
    /// <summary><c>NONE</c>.</summary>
    public const string None = "NONE";

    /// <summary><c>TOO_MANY_DIMS</c>.</summary>
    public const string TooManyDims = "TOO_MANY_DIMS";
}
/// <summary>Values of the <c>RuleType</c> enumeration.</summary>
public static class ManagementZoneRuleTypeValues
{
    /// <summary><c>APPMON_SERVER</c>.</summary>
    public const string AppmonServer = "APPMON_SERVER";

    /// <summary><c>APPMON_SYSTEM_PROFILE</c>.</summary>
    public const string AppmonSystemProfile = "APPMON_SYSTEM_PROFILE";

    /// <summary><c>AWS_ACCOUNT</c>.</summary>
    public const string AwsAccount = "AWS_ACCOUNT";

    /// <summary><c>AWS_APPLICATION_LOAD_BALANCER</c>.</summary>
    public const string AwsApplicationLoadBalancer = "AWS_APPLICATION_LOAD_BALANCER";

    /// <summary><c>AWS_AUTO_SCALING_GROUP</c>.</summary>
    public const string AwsAutoScalingGroup = "AWS_AUTO_SCALING_GROUP";

    /// <summary><c>AWS_CLASSIC_LOAD_BALANCER</c>.</summary>
    public const string AwsClassicLoadBalancer = "AWS_CLASSIC_LOAD_BALANCER";

    /// <summary><c>AWS_NETWORK_LOAD_BALANCER</c>.</summary>
    public const string AwsNetworkLoadBalancer = "AWS_NETWORK_LOAD_BALANCER";

    /// <summary><c>AWS_RELATIONAL_DATABASE_SERVICE</c>.</summary>
    public const string AwsRelationalDatabaseService = "AWS_RELATIONAL_DATABASE_SERVICE";

    /// <summary><c>AZURE</c>.</summary>
    public const string Azure = "AZURE";

    /// <summary><c>BROWSER_MONITOR</c>.</summary>
    public const string BrowserMonitor = "BROWSER_MONITOR";

    /// <summary><c>CLOUD_APPLICATION</c>.</summary>
    public const string CloudApplication = "CLOUD_APPLICATION";

    /// <summary><c>CLOUD_APPLICATION_NAMESPACE</c>.</summary>
    public const string CloudApplicationNamespace = "CLOUD_APPLICATION_NAMESPACE";

    /// <summary><c>CLOUD_FOUNDRY_FOUNDATION</c>.</summary>
    public const string CloudFoundryFoundation = "CLOUD_FOUNDRY_FOUNDATION";

    /// <summary><c>CUSTOM_APPLICATION</c>.</summary>
    public const string CustomApplication = "CUSTOM_APPLICATION";

    /// <summary><c>CUSTOM_DEVICE</c>.</summary>
    public const string CustomDevice = "CUSTOM_DEVICE";

    /// <summary><c>CUSTOM_DEVICE_GROUP</c>.</summary>
    public const string CustomDeviceGroup = "CUSTOM_DEVICE_GROUP";

    /// <summary><c>DATA_CENTER_SERVICE</c>.</summary>
    public const string DataCenterService = "DATA_CENTER_SERVICE";

    /// <summary><c>ENTERPRISE_APPLICATION</c>.</summary>
    public const string EnterpriseApplication = "ENTERPRISE_APPLICATION";

    /// <summary><c>ESXI_HOST</c>.</summary>
    public const string EsxiHost = "ESXI_HOST";

    /// <summary><c>EXTERNAL_MONITOR</c>.</summary>
    public const string ExternalMonitor = "EXTERNAL_MONITOR";

    /// <summary><c>HOST</c>.</summary>
    public const string Host = "HOST";

    /// <summary><c>HOST_GROUP</c>.</summary>
    public const string HostGroup = "HOST_GROUP";

    /// <summary><c>HTTP_MONITOR</c>.</summary>
    public const string HttpMonitor = "HTTP_MONITOR";

    /// <summary><c>KUBERNETES_CLUSTER</c>.</summary>
    public const string KubernetesCluster = "KUBERNETES_CLUSTER";

    /// <summary><c>KUBERNETES_SERVICE</c>.</summary>
    public const string KubernetesService = "KUBERNETES_SERVICE";

    /// <summary><c>MOBILE_APPLICATION</c>.</summary>
    public const string MobileApplication = "MOBILE_APPLICATION";

    /// <summary><c>MULTIPROTOCOL_MONITOR</c>.</summary>
    public const string MultiprotocolMonitor = "MULTIPROTOCOL_MONITOR";

    /// <summary><c>OPENSTACK_ACCOUNT</c>.</summary>
    public const string OpenstackAccount = "OPENSTACK_ACCOUNT";

    /// <summary><c>PROCESS_GROUP</c>.</summary>
    public const string ProcessGroup = "PROCESS_GROUP";

    /// <summary><c>QUEUE</c>.</summary>
    public const string Queue = "QUEUE";

    /// <summary><c>SERVICE</c>.</summary>
    public const string Service = "SERVICE";

    /// <summary><c>WEB_APPLICATION</c>.</summary>
    public const string WebApplication = "WEB_APPLICATION";
}
