using DataSet;
using Enity;
using LogModule;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MesMoudle.MesInterface;

namespace MesMoudle
{
    public class MesInterface
    {
        //public RabbitMQService RabbitMQService;

        public bool Connect()
        {
            try
            {
                //RabbitMQService = new RabbitMQService(MesParam.Instance.MqAddress, MesParam.Instance.MqUserID, MesParam.Instance.MqPassword,
                //                                      MesParam.Instance.ExchangeName, MesParam.Instance.MqQueueName);
                //RabbitMQService.Initialize();

                return true;
            }
            catch
            {
                return false;
            }            
        }

        public MesResponseDataKit HttpPost<T>(string interfaceName, string interfaceAddr, MesRequestDataKit requestData, string requestTransId)
        {
            bool ret = false;
            string requestJsonData = "";
            string responseJsonData = "";

            Stopwatch ElapsedTime = new Stopwatch();
            ElapsedTime.Start();

            MesResponseDataKit responseData = Activator.CreateInstance(typeof(T)) as MesResponseDataKit;

            try
            {
                requestJsonData = IOExtension.ConvertJsonStr(requestData);

                if (!string.IsNullOrEmpty(requestJsonData))
                {
                    if (!string.IsNullOrEmpty(interfaceAddr))
                    {
                        responseJsonData = HttpUtil.Post(interfaceAddr, requestJsonData);

                        responseData = JsonConvert.DeserializeObject<T>(responseJsonData) as MesResponseDataKit;
                        if (responseData != null)
                        {
                            ret = true;
                            //if (requestTransId != responseData.transId)
                            //{
                            //    responseData.resultCode = "1";
                            //    responseData.resultMsg = "发送与反馈交易ID不一致";
                            //}
                        }
                        else
                        {
                            responseData = Activator.CreateInstance(typeof(T)) as MesResponseDataKit;
                            responseData.resultCode = "1";
                            responseData.resultMsg = "返回数据为空";
                        }
                    }
                    else
                    {
                        responseData.resultCode = "1";
                        responseData.resultMsg = "接口地址为空";
                    }
                }
                else
                {
                    responseData.resultCode = "1";
                    responseData.resultMsg = "发送数据为空";
                }
            }
            catch (Exception ex)
            {
                responseData.resultCode = "1";
                responseData.resultMsg = "接口调用异常:" + ex.Message.Replace(',', '，');
            }
            finally
            {
                ElapsedTime.Stop();

                MesInterfaceLogDataKit mesInterfaceLogData;
                if (ret)
                {
                    mesInterfaceLogData = new MesInterfaceLogDataKit(interfaceName, interfaceAddr, OptimizeJsonString(requestJsonData).Replace(',', '，'),
                                                                     OptimizeJsonString(responseJsonData).Replace(',', '，'), responseData.resultCode == "0", 
                                                                     ElapsedTime.ElapsedMilliseconds.ToString("f0"));
                }
                else
                {
                    mesInterfaceLogData = new MesInterfaceLogDataKit(interfaceName, interfaceAddr, OptimizeJsonString(requestJsonData).Replace(',', '，'),
                                                                     responseData.resultMsg, false, ElapsedTime.ElapsedMilliseconds.ToString("f0"));
                }

                ALogHelper.ReceiveMesLogData(mesInterfaceLogData);
                Logger.Data.ReceiveTransferData(mesInterfaceLogData);
            }

            return responseData;
        }

        public MesResponseDataKit UploadLimitVerify(LimitVerifyDataKit data)
        {
            return null;
        }

        public MesResponseDataKit UploadNGPicture(NGPictureDataKit data)
        {
            return null;
        }

        public LoginVerifyResponseDataKit UserLoginVerify(UserLoginVerifyDataKit data)
        {
            LoginVerifyResponseDataKit mesResponseData = (LoginVerifyResponseDataKit)HttpPost<LoginVerifyResponseDataKit>
                                                         ("登陆验证", MesParam.Instance.UserLoginVerifyIAddr, data, data.transId);
            
            return mesResponseData;
        }

        public ObtainProceInfoResponseDataKit ObtainProcessingInformation(ObtainProcessingInfoDataKit data)
        {
            ObtainProceInfoResponseDataKit mesResponseData = (ObtainProceInfoResponseDataKit)HttpPost<ObtainProceInfoResponseDataKit>
                                                             ("获取参数与工单", MesParam.Instance.ObtainProcessingInfoIAddr, data, data.transId);

            return mesResponseData;
        }

        public MesResponseDataKit MachStatusReport(MachStatusReportDataKit data)
        {
            MesResponseDataKit mesResponseData = (MesResponseDataKit)HttpPost<MesResponseDataKit>
                                                 ("设备状态上报", MesParam.Instance.MachStatusReportIAddr, data, data.transId);

            return mesResponseData;
        }

        public MesResponseDataKit MachAlarmReport(MachAlarmReportDataKit data)
        {
            MesResponseDataKit mesResponseData = (MesResponseDataKit)HttpPost<MesResponseDataKit>
                                                 ("设备报警上报", MesParam.Instance.MachAlarmReportIAddr, data, data.transId);

            return mesResponseData;
        }

        public FeedingResponseDataKit FeedingReport(FeedingReportDataKit data)
        {
            FeedingResponseDataKit mesResponseData = (FeedingResponseDataKit)HttpPost<FeedingResponseDataKit>
                                                     ("设备上料", MesParam.Instance.FeedingReportIAddr, data, data.transId);

            return mesResponseData;
        }

        public MesResponseDataKit UnloadReport(UnloadReportDataKit data)
        {
            MesResponseDataKit mesResponseData = (MesResponseDataKit)HttpPost<MesResponseDataKit>
                                                 ("设备下料", MesParam.Instance.UnloadReportIAddr, data, data.transId);

            return mesResponseData;
        }

        public MesResponseDataKit MachProcParamCollect(MachProcParCollDataKit data)
        {
            MesResponseDataKit mesResponseData = (MesResponseDataKit)HttpPost<MesResponseDataKit>
                                                 ("设备过程参数采集", MesParam.Instance.MachProcParamCollectIAddr, data, data.transId);

            return mesResponseData;

            //bool ret = false;
            //string requestJsonData = "";
            //string responseJsonData = "";

            //Stopwatch ElapsedTime = new Stopwatch();
            //ElapsedTime.Start();

            //MesResponseDataKit responseData = new MesResponseDataKit();

            //try
            //{
            //    requestJsonData = IOExtension.ConvertJsonStr(data);

            //    if (!string.IsNullOrEmpty(requestJsonData))
            //    {
            //        RabbitMQService.PublishMessage(requestJsonData);

            //        // 开始消费消息
            //        RabbitMQService.StartConsuming(async (message) =>
            //        {
            //            responseJsonData = message;
            //            await Task.Delay(1000); // 模拟异步处理
            //        });

            //        responseData = JsonConvert.DeserializeObject<MesResponseDataKit>(responseJsonData);
            //        if (responseData != null)
            //        {
            //            ret = true;
            //            if (data.transId != responseData.transId)
            //            {
            //                responseData.resultCode = "1";
            //                responseData.resultMsg = "发送与反馈交易ID不一致";
            //            }
            //        }
            //        else
            //        {
            //            responseData = new MesResponseDataKit();
            //            responseData.resultCode = "1";
            //            responseData.resultMsg = "返回数据为空";
            //        }
            //    }
            //    else
            //    {
            //        responseData.resultCode = "1";
            //        responseData.resultMsg = "发送数据为空";
            //    }
            //}
            //catch (Exception ex)
            //{
            //    responseData.resultCode = "1";
            //    responseData.resultMsg = "接口调用异常:" + ex.Message.Replace(',', '，');
            //}
            //finally
            //{
            //    ElapsedTime.Stop();

            //    MesInterfaceLogDataKit mesInterfaceLogData;
            //    if (ret)
            //    {
            //        mesInterfaceLogData = new MesInterfaceLogDataKit("设备过程参数采集", MesParam.Instance.MqAddress, requestJsonData.Replace(',', '，'), responseJsonData.Replace(',', '，'),
            //                                                         responseData.resultCode == "0", ElapsedTime.ElapsedMilliseconds.ToString("f0"));
            //    }
            //    else
            //    {
            //        mesInterfaceLogData = new MesInterfaceLogDataKit("设备过程参数采集", MesParam.Instance.MqAddress, requestJsonData.Replace(',', '，'), responseData.resultMsg,
            //                                                         false, ElapsedTime.ElapsedMilliseconds.ToString("f0"));
            //    }

            //    ALogHelper.ReceiveMesLogData(mesInterfaceLogData);
            //    Logger.Data.ReceiveTransferData(mesInterfaceLogData);
            //}

            //return responseData;
        }

        public CompInstallResponseDataKit ComponentInstallation(ComponentInstallDataKit data)
        {
            CompInstallResponseDataKit mesResponseData = (CompInstallResponseDataKit)HttpPost<CompInstallResponseDataKit>
                                                         ("零部件上机", MesParam.Instance.ComponentInstallationIAddr, data, data.transId);

            return mesResponseData;
        }

        public MesResponseDataKit ComponentRemoval(ComponentRemovalDataKit data)
        {
            MesResponseDataKit mesResponseData = (MesResponseDataKit)HttpPost<MesResponseDataKit>
                                                 ("零部件下机", MesParam.Instance.ComponentRemovalIAddr, data, data.transId);

            return mesResponseData;
        }

        public MesResponseDataKit ToolingUsage(ToolingUsageDataKit data)
        {
            MesResponseDataKit mesResponseData = (MesResponseDataKit)HttpPost<MesResponseDataKit>
                                                 ("零部件使用寿命上传", MesParam.Instance.ToolingUsageIAddr, data, data.transId);

            return mesResponseData;
        }

        public InboundResponseDataKit InboundCheckAndData(InboundCheckDataKit data)
        {
            InboundResponseDataKit mesResponseData = (InboundResponseDataKit)HttpPost<InboundResponseDataKit>
                                                     ("条码入站", MesParam.Instance.InboundCheckAndDataIAddr, data, data.transId);

            return mesResponseData;
        }

        public MesResponseDataKit OutboundCheckAndData(OutboundCheckDataKit data)
        {
            MesResponseDataKit mesResponseData = (MesResponseDataKit)HttpPost<MesResponseDataKit>
                                                 ("条码出站", MesParam.Instance.OutboundCheckAndDataIAddr, data, data.transId);

            return mesResponseData;
        }

        Random random = new Random();
        public string GetMesTransId()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssfff") + random.Next(0, 100000).ToString("00000");
        }

        public static JToken OptimizeJson(JToken token)
        {
            if (token is JObject obj)
            {
                var result = new JObject();
                foreach (var property in obj.Properties())
                {
                    result[property.Name] = OptimizeJson(property.Value);
                }
                return result;
            }
            else if (token is JArray arr)
            {
                if (arr.Count > 1 && arr.All(item => item is JObject))
                {
                    var result = new JObject();
                    var firstItem = arr.First as JObject;
                    foreach (var property in firstItem.Properties())
                    {
                        var key = property.Name;
                        result[key] = new JArray(arr.Select(item => OptimizeJson(item[key])));
                    }
                    return result;
                }
                else
                {
                    return new JArray(arr.Select(OptimizeJson));
                }
            }
            else
            {
                return token;
            }
        }

        public static string OptimizeJsonString(string jsonString)
        {
            var token = JToken.Parse(jsonString);
            var optimized = OptimizeJson(token);
            return optimized.ToString(Newtonsoft.Json.Formatting.None);
        }
    }
}
