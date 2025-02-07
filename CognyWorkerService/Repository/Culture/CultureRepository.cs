
using CognyWorkerService.DTOs.Culture;
using CognyWorkerService.DTOs.RM;
using CognyWorkerService.Services;
using CognyWorkerServiceService.Context;
using CognyWorkerServiceService.DTOs.Culture;
using Dapper;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace CognyWorkerService.Repository.Culture
{
    public class CultureRepository 
    {

        private readonly DapperContext _context;
        private readonly Helper _Helper;

        public CultureRepository(DapperContext context, Helper Helper)
        {
            _context = context; 
            _Helper = Helper;
        }

        public Task Postar(UsersRmDTO user,bool update,ParamDTO param)
        {
            UserImporterDTO userImporterDTO = new UserImporterDTO();

            UserImporter userImporter = new UserImporter();

            userImporter.send_invite_mails = false;

            userImporter.data = Mapper(user).ToArray();

            userImporterDTO.user_importer = userImporter;

            //var secret = AppSettings.GetValue(AppSettings.QultureSecret);
            var secret = param.TOKENQULTURE;

            HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            //string url = AppSettings.GetValue(AppSettings.BaseUrl)+ "/api_integration/user_importers";
            string url = param.APIURL + "/api_integration/user_importers";

            string token = "Token token=" + secret;

            client.DefaultRequestHeaders.Add("Authorization", token);

            var jsonEnvio = JsonConvert.SerializeObject(userImporterDTO);

            jsonEnvio = jsonEnvio.Replace("subs1ccusto", "af02a911-6a53-4747-9490-5953b6c1c1fc");

            jsonEnvio = jsonEnvio.Replace("subs2diretoria", "574dc488-7d07-4f21-99d8-1ddff7b01f0a");

            var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");

            contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            //##############################################
            HttpResponseMessage resp =  client.PostAsync(url, contentString).Result;
            //##############################################

            if (resp.IsSuccessStatusCode)
            {
                var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                if (jsonRetorno != null && jsonRetorno != "")
                {
                    try
                    {
                        var retQulture = JsonConvert.DeserializeObject<ResponseUserImporterDTO>(jsonRetorno);
                        //string query = "";
                        //if (update)
                        //{
                        //    query = $"update ZMDPARAMSOLEXTERNALID set RECMODIFIEDBY = 'INTEGRADOR',RECMODIFIEDON = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                        //   $"ULTIMAATUDALIZACAO = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' ,IMPORTADO = 'true' " +
                        //   $"where CODCOLIGADA = '{user.codcoligada}' and ORIGEM = 'QULTURE' and INDINTERNO = '{user.chapa}'";
                        //}
                        //else
                        //{
                        //    query = "insert into ZMDPARAMSOLEXTERNALID " +
                        //   "(CODCOLIGADA,ORIGEM,IDEXTERNO,INDINTERNO," +
                        //   "RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON," +
                        //   "ULTIMAATUDALIZACAO,IMPORTADO) " +
                        //   "values" +
                        //   $"('{user.codcoligada}','QULTURE','{retQulture.user_importer.id}','{user.chapa}'," +
                        //   $"'INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}'," +
                        //   $"'{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','true')";
                        //}

                        //using (var connection = _context.CreateConnection())
                        //{
                        //    var result = connection.Execute(query);

                        //    connection.Close();
                        //    connection.Dispose();
                        //}

                        var tipo = "";
                        if (update == true)
                            tipo = "atualizado";
                        else
                            tipo = "integrado";

                        _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} {tipo} com sucesso!\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                        _Helper.InsertLog($"{user.codcoligada}", "QULTURE", jsonEnvio, jsonRetorno, "A");
                        retQulture = null;

                    }
                    catch (Exception ex)
                    {
                        _Helper.InsertLog($"{user.codcoligada}", "QULTURE", jsonEnvio, jsonRetorno + "\n Exception: "+ ex.Message, "E");
                    }
                }
                else
                {
                    _Helper.InsertLog($"{user.codcoligada}", "QULTURE", jsonEnvio, $"{jsonRetorno}", "E");
                }
            }
            else
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} não importado, {resp.Content.ReadAsStringAsync().Result}\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                _Helper.InsertLog($"{user.codcoligada}", "QULTURE", jsonEnvio, resp.Content.ReadAsStringAsync().Result, "E");
            }
            
            return Task.CompletedTask;
        }

        public async Task<Tuple<bool, ContractsDTO>> GetUsuarioByCPF(UsersRmDTO user,int x,ParamDTO param)
        {
            var client = new HttpClient();
            var resp = new HttpResponseMessage();
            ContractsDTO? retQulture;

            try
            {

                //var secret = AppSettings.GetValue(AppSettings.QultureSecret);
               
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string url = param.APIURL + $"/api_integration/contracts?with_email_or_cpf={user.cpf}";

                string token = "Token token=" + param.TOKENQULTURE;

                client.DefaultRequestHeaders.Add("Authorization", token);

                //##############################################
                 resp = await client.GetAsync(url);
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {

                        retQulture = JsonConvert.DeserializeObject<ContractsDTO>(jsonRetorno);
                        if (retQulture != null)
                        {
                            if (retQulture.contracts != null)
                            {
                                if (retQulture.contracts.Count() > 0)
                                    return new Tuple<bool, ContractsDTO>(true, retQulture);
                                else
                                    return new Tuple<bool, ContractsDTO>(false, retQulture);
                            }
                        }

                        return new Tuple<bool, ContractsDTO>(true, new ContractsDTO());

                    }
                    else
                    {
                        return new Tuple<bool, ContractsDTO>(false, new ContractsDTO());
                    }
                }
                else
                {
                    return new Tuple<bool, ContractsDTO>(false, new ContractsDTO());
                }
            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing CultureJob. " + e.Message, $"QultureImports_Col{param.CODCOLIGADA}_");
                Console.WriteLine("Received an error when executing CultureJob. " + e.Message);
                return new Tuple<bool, ContractsDTO>(false, new ContractsDTO());
            }
            finally 
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public bool InserirUsuarioMetadados(ContractsDTO Usuario, UsersRmDTO user, ParamDTO param)
        {
            try
            {
                var querySelect = "select INDINTERNO from ZMDPARAMSOLEXTERNALID where " +
                        $"CODCOLIGADA = '{user.codcoligada}' and ORIGEM = 'QULTURE' and " +
                        $"IDEXTERNO = '{Usuario.contracts.FirstOrDefault().id}'";


                using (var connection = _context.CreateConnection())
                {
                    var contem = connection.Query(querySelect);

                    if(contem.Count() == 0)
                    {
                        var queryInsert = "insert into ZMDPARAMSOLEXTERNALID " +
                                "(CODCOLIGADA,ORIGEM,IDEXTERNO,INDINTERNO," +
                                "RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON," +
                                "ULTIMAATUDALIZACAO,IMPORTADO) " +
                                "values" +
                                $"('{user.codcoligada}','QULTURE','{Usuario.contracts.FirstOrDefault().id}','{user.chapa}'," +
                                $"'INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}'," +
                                $"'{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','true')";

                        var result = connection.Execute(queryInsert);

                        if (result != 1)
                        {
                            _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} não atualizado!\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                        }
                    }
                    else 
                    {
                        var queryUpdate = $"update ZMDPARAMSOLEXTERNALID set RECMODIFIEDBY = 'INTEGRADOR',RECMODIFIEDON = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                           $"ULTIMAATUDALIZACAO = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' ,IMPORTADO = 'true' " +
                           $"where CODCOLIGADA = '{user.codcoligada}' and ORIGEM = 'QULTURE' and INDINTERNO = '{user.chapa}'";

                        var result = connection.Execute(queryUpdate);

                        if (result != 1)
                        {
                            _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} não atualizado!\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }

                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} atualizado com sucesso!\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                return true;
            }
            catch (Exception ex)
            {
                if(ex.HResult != -2146232060)
                {
                    _Helper.InsertLog($"{user.codcoligada}", "QULTURE", "Erro ao inserir o usuario no metadados, o usuario foi importado via planilha", "AtualizaUsuarioMetadados \n Exception: " + ex.Message, "E");
                }
                return false;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public bool AtualizarUsuarioMetadados(ContractsDTO Usuario, UsersRmDTO user, ParamDTO param)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var queryUpdate = $"update ZMDPARAMSOLEXTERNALID set IDEXTERNO = '{Usuario.contracts.FirstOrDefault().id}'," +
                        $"RECMODIFIEDBY = 'INTEGRADOR',RECMODIFIEDON = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                        $"ULTIMAATUDALIZACAO = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' ,IMPORTADO = 'true' " +
                        $"where CODCOLIGADA = '{user.codcoligada}' and ORIGEM = 'QULTURE' and INDINTERNO = '{user.chapa}'";

                    var result = connection.Execute(queryUpdate);

                    if (result != 1)
                    {
                        _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} não atualizado!\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                    }

                    connection.Close();
                    connection.Dispose();
                }

                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} atualizado com sucesso!\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                
                return true;
            }
            catch (Exception ex)
            {
                if (ex.HResult != -2146232060)
                {
                    _Helper.InsertLog($"{user.codcoligada}", "QULTURE", "Erro ao inserir o usuario no metadados, o usuario foi importado via planilha", "AtualizaUsuarioMetadados \n Exception: " + ex.Message, "E");
                }
                return false;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private List<DadosUsuario> Mapper(UsersRmDTO usersRm)
        {
            var DadosUsr = new List<DadosUsuario>();
            List<string> _tags = new List<string>();

            try
            {
                _tags.Add(usersRm.tipopessoa == null ? "" : usersRm.tipopessoa);
                if(usersRm.tag != null && usersRm.tag != "")
                _tags.Add(usersRm.tag);

                var dados = new DadosUsuario()
                {
                    name = usersRm.name,
                    active = usersRm.active,
                    email = usersRm.email,
                    tags = _tags.ToArray(),
                    supervisor_email = usersRm.supervisor_email,
                    supervisor_cpf = usersRm.supervisor_cpf,
                    area = usersRm.area,
                    location = usersRm.location,
                    level = usersRm.level,
                    rg = usersRm.rg,
                    cpf = usersRm.cpf.Replace(".","").Replace("-","").Replace("/",""),
                    country = usersRm.country,
                    education = usersRm.education,
                    department = usersRm.department,
                    job_title = usersRm.job_title,
                    nickname = usersRm.nickname,
                    sex = usersRm.sex,
                    gender = usersRm.gender,
                    remove_supervisor = usersRm.remove_supervisor,
                    termination_reason = usersRm.termination_reason,
                    termination_cause = usersRm.termination_cause,
                    birth_date = usersRm.birth_date.ToString("yyyy-MM-dd"),
                    termination_date = usersRm.termination_date,
                    admission_date = usersRm.admission_date.ToString("yyyy-MM-dd"),
                    last_career_move_date = usersRm.last_career_move_date.ToString("yyyy-MM-dd"),
                    subs1ccusto = usersRm.ccusto,
                    subs2diretoria = usersRm.diretoria,
                    external_uid = usersRm.chapa
                };

                DadosUsr.Add(dados);

                return DadosUsr;
            }
            finally 
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

        }

    }
}
