using System;
using System.Collections.Generic;
using System.Text;
using Trivial.Net;

namespace LarkSuite;

internal static partial class LarkUrls
{
    public const string ApplicationStateChange = "hire.application.stage_changed_v1";

    public const string Interviews = "https://open.feishu.cn/open-apis/hire/v1/interviews";
    public const string InterviewByTalent = "https://open.feishu.cn/open-apis/hire/v1/interviews/get_by_talent";
    public const string InterviewMinutes = "https://open.feishu.cn/open-apis/hire/v1/minutes";
    public const string HireTalent = "https://open.feishu.cn/open-apis/hire/v2/talents/";
    public const string HireTalents = "https://open.feishu.cn/open-apis/hire/v1/talents/";
    public const string ApplicationDetails = "https://open.feishu.cn/open-apis/hire/v1/applications/{0}/get_detail";
    public const string Applications = "https://open.feishu.cn/open-apis/hire/v1/applications/";
    public const string HireJobs = "https://open.feishu.cn/open-apis/hire/v1/jobs";
    public const string HireJob = "https://open.feishu.cn/open-apis/hire/v1/jobs/{0}/get_detail";
    public const string Attachments = "https://open.feishu.cn/open-apis/hire/v1/attachments/";
    public const string HireOfferByApplication = "https://open.feishu.cn/open-apis/hire/v1/applications/{0}/offer";
    public const string HireOfferDetails = "https://open.feishu.cn/open-apis/hire/v1/offers/{0}";
}
