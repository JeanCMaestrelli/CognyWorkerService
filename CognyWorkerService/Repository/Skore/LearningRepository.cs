using CognyWorkerService.DTOs;
using CognyWorkerService.DTOs.Culture;
using CognyWorkerService.DTOs.RM;
using CognyWorkerService.DTOs.Skore;
using CognyWorkerService.Services;
using CognyWorkerServiceService.Context;
using CognyWorkerServiceService.DTOs.Culture;
using Dapper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using static CognyWorkerService.DTOs.Skore.SkListUserDTO;

namespace CognyWorkerService.Repository.Skore
{
    public class LearningRepository
    {
        private readonly DapperContext _context;
        private readonly Helper _Helper;
        private readonly IConfiguration AppSettings;
        public LearningRepository(DapperContext context, Helper Helper, IConfiguration appSettings)
        {
            _context = context;
            _Helper = Helper;
            AppSettings = appSettings;
        }

        public async Task<ResponseDtoWithData<GetTeamResponseDTO>> GetTeamLearning(ParamDTO param,string team)
        {
            var client = new HttpClient();
            var resp = new HttpResponseMessage();
            GetTeamResponseDTO? retLearning;

            try
            {
                var sectionToken = "Bearer " + param.TOKEN;

                var baseurl = AppSettings.GetSection("Learning").GetSection("baseTeamUrl").Value;

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string url = baseurl + $"/v1/teams?search={team}";

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                //##############################################
                resp = await client.GetAsync(url);
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {

                        retLearning = JsonConvert.DeserializeObject<GetTeamResponseDTO>(jsonRetorno);
                        if (retLearning != null)
                        {
                            if (retLearning.items != null)
                            {
                                if (retLearning.items.Count() > 0)
                                {
                                    List<GetTeamResponseDTO> ret = new();

                                    ret.Add(retLearning);

                                    return new ResponseDtoWithData<GetTeamResponseDTO>
                                    {
                                        IsOk = true,
                                        Data = ret
                                    };
                                }
                                else
                                {
                                    return new ResponseDtoWithData<GetTeamResponseDTO>
                                    {
                                        IsOk = false
                                    };
                                }
                            }
                        }
                    }
                }

                return new ResponseDtoWithData<GetTeamResponseDTO>
                {
                    IsOk = false
                };

            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro GetTeam: { e.Message }\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                Console.WriteLine("Erro GetTeam: " + e.Message);
                return new ResponseDtoWithData<GetTeamResponseDTO>
                {
                    IsOk = false
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public async Task<ResponseDtoWithData<GetTeamResponseDTO>> GetAllTeamLearning(ParamDTO param)
        {
            var client = new HttpClient();
            var resp = new HttpResponseMessage();
            GetTeamResponseDTO? retLearning;

            try
            {
                var sectionToken = "Bearer " + param.TOKEN;

                var baseurl = AppSettings.GetSection("Learning").GetSection("baseTeamUrl").Value;

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string url = baseurl + $"/v1/teams";

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                //##############################################
                resp = await client.GetAsync(url);
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {

                        retLearning = JsonConvert.DeserializeObject<GetTeamResponseDTO>(jsonRetorno);
                        if (retLearning.total > 0)
                        {
                            if (retLearning.items.Count() > 0)
                            {
                                List<GetTeamResponseDTO> ret = new();

                                ret.Add(retLearning);

                                return new ResponseDtoWithData<GetTeamResponseDTO>
                                {
                                    IsOk = true,
                                    Data = ret
                                };
                            }
                            else
                            {
                                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Sem times cadastrados.\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                                return new ResponseDtoWithData<GetTeamResponseDTO>
                                {
                                    IsOk = false
                                };
                            }
                        }
                        else
                        {
                            _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro GetAllTeams: {resp.RequestMessage}\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                            return new ResponseDtoWithData<GetTeamResponseDTO>
                            {
                                IsOk = false
                            };
                        }
                    }
                    else
                    {
                        _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro GetAllTeams: {resp.RequestMessage}\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                        return new ResponseDtoWithData<GetTeamResponseDTO>
                        {
                            IsOk = false
                        };
                    }
                }
                else 
                {
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro GetAllTeams: {resp.RequestMessage}\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                    return new ResponseDtoWithData<GetTeamResponseDTO>
                    {
                        IsOk = false
                    };
                }

            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro GetTeam: {e.Message}\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                Console.WriteLine("Erro GetTeam: " + e.Message);
                return new ResponseDtoWithData<GetTeamResponseDTO>
                {
                    IsOk = false
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public async Task<ResponseDtoWithData<ResponseTeamsRmDTO>> CriarTimesLearning(ParamDTO param,string nome)
        {
            var client = new HttpClient();
            var resp = new HttpResponseMessage();
            List<ResponseTeamsRmDTO>? retLearning;

            try
            {
                var sectionToken = "Bearer " + param.TOKEN;

                var baseurl = AppSettings.GetSection("Learning").GetSection("baseTeamUrl").Value;

                int[] team_ids = [];

                var json = new
                {
                    name = nome,
                    user_ids = team_ids,
                    space_ids = team_ids
                };

                var jsonEnvio = JsonConvert.SerializeObject(json);

                var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");

                contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                string url = baseurl + $"/v1/teams";

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                //##############################################
                resp = await client.PostAsync(url, contentString);
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        retLearning = new();
                        var retornoLearning = JsonConvert.DeserializeObject<ResponseTeamsRmDTO>(jsonRetorno);
                        if (retornoLearning != null)
                        {
                            retLearning.Add(retornoLearning);
                            return new ResponseDtoWithData<ResponseTeamsRmDTO>
                            {
                                IsOk = true,
                                Data = retLearning
                            };
                        }

                        return new ResponseDtoWithData<ResponseTeamsRmDTO>
                        {
                            IsOk = false,
                            Data = retLearning
                        };
                    }
                    else
                    {
                        return new ResponseDtoWithData<ResponseTeamsRmDTO>
                        {
                            IsOk = false,
                            Data = new List<ResponseTeamsRmDTO>()
                        };
                    }
                }
                else
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao criar time \"{nome}\" na api do learning. " + resp.ReasonPhrase + "\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                    return new ResponseDtoWithData<ResponseTeamsRmDTO>
                    {
                        IsOk = false,
                        Data = new List<ResponseTeamsRmDTO>()
                    };
                }
            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao criar time na api do learning. " + e.Message + "\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                Console.WriteLine("Erro ao requisitar token. " + e.Message);
                return new ResponseDtoWithData<ResponseTeamsRmDTO>
                {
                    IsOk = false,
                    Data = new List<ResponseTeamsRmDTO>()
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public bool CriarTimesMetadados(int codcoligada, string idinterno, string idexterno, string times,string nome)
        {
            try
            {
                var connection = _context.CreateConnection();
                
                var queryInsert = "insert into ZMD_ID_TEAMS_LEARNING_RM " +
                        "(CODCOLIGADA,IDINTERNO,IDEXTERNO,TIMES,NOME," +
                        "RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON) " +
                        "values" +
                        $"('{codcoligada}','{idinterno}','{idexterno}','{times}','{nome}'," +
                        $"'INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}')";

                var result = connection.Execute(queryInsert);

                connection.Close();
                connection.Dispose();

                if (result != 1)
                {
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $"Erro ao inserir time no metadados!\n", $"LearningImports_Col{codcoligada}_");
                    return false;
                }

                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Time {nome} inserido com sucesso!\n", $"LearningImports_Col{codcoligada}_");
                
                return true;
            }
            catch (Exception ex)
            {
                if (ex.HResult != -2146232060)
                {
                    _Helper.InsertLog($"{codcoligada}", "LEARNING", "Erro ao time o usuario no metadados", "AtualizaUsuarioMetadados \n Exception: " + ex.Message, "E");
                }
                return false;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public ResponseDtoWithData<TeamsRmDTO>VerificarRelacionamentoTimes(int codcoligada, string idinterno, string idexterno,string times,string nome)
        {
            try
            {
                var query = $"SELECT * FROM ZMD_ID_TEAMS_LEARNING_RM " +
                    $"WHERE " +
                    $"CODCOLIGADA = {codcoligada} and IDINTERNO = '{idinterno}' and IDEXTERNO = '{idexterno}' and TIMES = '{times}' and NOME = '{nome}'";

                using (var connection = _context.CreateConnection()) 
                {
                    var result = connection.Query<TeamsRmDTO>(query);

                    connection.Close();
                    connection.Dispose();

                    if(result.Count() > 0)
                    {
                        return new ResponseDtoWithData<TeamsRmDTO>
                        {
                            IsOk = true,
                            Data = result.ToList(),
                        };
                    }
                    else 
                    {
                        return new ResponseDtoWithData<TeamsRmDTO>
                        {
                            IsOk = false,
                            Data = result.ToList(),
                        };
                    }
                    
                }
            }
            catch (Exception ex)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao consultar relacionamento de ids Learning e RM: {ex.Message}\n", $"LearningImports_Col{codcoligada}_");
                return new ResponseDtoWithData<TeamsRmDTO>
                {
                    IsOk = false
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public bool VerificarTimes(List<UsersRmDTO> users,ParamDTO param)
        {
            bool isOk = true;

            ResponseDtoWithData<GetTeamResponseDTO> getTimeLear = GetAllTeamLearning(param).Result;

            if(getTimeLear.IsOk)
            {
                var times = getTimeLear.Data[0].items;

                //Diretoria
                foreach (var user in users)
                {
                    var idtime = times.FirstOrDefault(y => y.name.ToUpper() == user.diretoria.ToUpper());
                    if(idtime == null)
                    {
                        var criarTimeDir = CriarTimesLearning(param, user.diretoria.ToUpper()).Result;
                        if (criarTimeDir.IsOk == true)
                        {
                            getTimeLear = GetAllTeamLearning(param).Result;
                            if (!getTimeLear.IsOk)
                            {
                                return false;
                            }
                            times = getTimeLear.Data[0].items;
                        }
                    }
                }

                //Seção - area
                foreach (var user in users)
                {
                    var idtime = times.FirstOrDefault(y => y.name.ToUpper() == user.area.ToUpper());
                    if (idtime == null)
                    {
                        var criarTimeDir = CriarTimesLearning(param, user.area.ToUpper()).Result;
                        if (criarTimeDir.IsOk == true)
                        {
                            getTimeLear = GetAllTeamLearning(param).Result;
                            if (!getTimeLear.IsOk)
                            {
                                return false;
                            }
                            times = getTimeLear.Data[0].items;
                        }
                    }
                }

                //Cargos -job_title
                foreach (var user in users)
                {
                    var idtime = times.FirstOrDefault(y => y.name.ToUpper() == user.job_title.ToUpper());
                    if (idtime == null)
                    {
                        var criarTimeDir = CriarTimesLearning(param, user.job_title.ToUpper()).Result;
                        if (criarTimeDir.IsOk == true)
                        {
                            getTimeLear = GetAllTeamLearning(param).Result;
                            if (!getTimeLear.IsOk)
                            {
                                return false;
                            }
                            times = getTimeLear.Data[0].items;
                        }
                    }
                }

                //Liderança
                foreach (var user in users)
                {
                    if(string.IsNullOrEmpty(user.tag))
                    { 
                        continue; 
                    }
                    var idtime = times.FirstOrDefault(y => y.name.ToUpper() == user.tag.Replace("Ç", "C").ToUpper());
                    if (idtime == null)
                    {
                        var criarTimeDir = CriarTimesLearning(param, user.tag.Replace("Ç","C").ToUpper()).Result;
                        if (criarTimeDir.IsOk == true)
                        {
                            getTimeLear = GetAllTeamLearning(param).Result;
                            if (!getTimeLear.IsOk)
                            {
                                return false;
                            }
                            times = getTimeLear.Data[0].items;
                        }
                    }
                }
            }
            else
            {
                return false;
            }

            return isOk;
        }

        public async Task<Tuple<bool, SkListUserDTO>> GetUsuarioByEmail(UsersRmDTO user, int x, ParamDTO param,bool sup = false)
        {
            var client = new HttpClient();
            var resp = new HttpResponseMessage();
            SkListUserDTO? retLearning;

            try
            {

                var sectionToken = param.TOKEN;

                var baseurl = AppSettings.GetSection("Learning").GetSection("baseUrl").Value;

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string? url = baseurl;

                if (sup)
                {
                    url += $"/v2/users?limit=1&email__eq={user.supervisor_email}";
                }
                else
                {
                    url += $"/v2/users?limit=1&email__eq={user.email}";
                }

                

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                //##############################################
                resp = await client.GetAsync(url);
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {

                        retLearning = JsonConvert.DeserializeObject<SkListUserDTO>(jsonRetorno);
                        if (retLearning != null)
                        {
                            if (retLearning.results != null)
                            {
                                if (retLearning.results.Count() > 0)
                                    return new Tuple<bool, SkListUserDTO>(true, retLearning);
                                else
                                    return new Tuple<bool, SkListUserDTO>(false, retLearning);
                            }
                        }

                        return new Tuple<bool, SkListUserDTO>(true, new SkListUserDTO());

                    }
                    else
                    {
                        return new Tuple<bool, SkListUserDTO>(false, new SkListUserDTO());
                    }
                }
                else
                {
                    return new Tuple<bool, SkListUserDTO>(false, new SkListUserDTO());
                }
            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing LearningJob. " + e.Message, $"LearningImports_Col{param.CODCOLIGADA}_");
                Console.WriteLine("Received an error when executing LearningJob. " + e.Message);
                return new Tuple<bool, SkListUserDTO>(false, new SkListUserDTO());
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public Tuple<bool, SkListUserDTO> CreateUserLearning(UsersRmDTO user,int x, ParamDTO param)
        {

            var client = new HttpClient();

            SkListUserDTO? retLearning;

            try
            {
                var User = Mapper(user, param);

                if ( User.name == null)
                {
                    return new Tuple<bool, SkListUserDTO>(false, new SkListUserDTO());
                }

                var sectionToken = param.TOKEN;

                var baseurl = AppSettings.GetSection("Learning").GetSection("baseUrl").Value;

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                var jsonEnvio = JsonConvert.SerializeObject(User);

                var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");

                contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                string url = baseurl + $"/v1/users";

                //##############################################
                HttpResponseMessage resp = client.PostAsync(url, contentString).Result;
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        retLearning = new SkListUserDTO();
                        var _retLearning = JsonConvert.DeserializeObject<Result>(jsonRetorno);
                        if (_retLearning != null)
                        {
                            retLearning.continuation = "1";
                            retLearning.results = [_retLearning];
                            if (retLearning.results != null)
                            {
                                if (retLearning.results.Count() > 0)
                                    return new Tuple<bool, SkListUserDTO>(true, retLearning);
                                else
                                    return new Tuple<bool, SkListUserDTO>(false, retLearning);
                            }
                        }

                        return new Tuple<bool, SkListUserDTO>(true, new SkListUserDTO());

                    }
                    else
                    {
                        return new Tuple<bool, SkListUserDTO>(false, new SkListUserDTO());
                    }
                }
                else
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        var ret = JsonConvert.DeserializeObject<responseCreateDTO>(jsonRetorno);
                        _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing LearningJob. " + ret.message, $"LearningImports_Col{param.CODCOLIGADA}_");
                    }

                    return new Tuple<bool, SkListUserDTO>(false, new SkListUserDTO());
                }
            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing LearningJob. " + e.Message, $"LearningImports_Col{param.CODCOLIGADA}_");
                Console.WriteLine("Received an error when executing LearningJob. " + e.Message);
                return new Tuple<bool, SkListUserDTO>(false, new SkListUserDTO());
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public Tuple<bool, ResponseUpdateUserDTO> UpdateUserLearning(UsersRmDTO user, int x, ParamDTO param)
        {
            var client = new HttpClient();

            ResponseUpdateUserDTO? retLearning;

            try
            {
                var User = Mapper(user, param);

                if (User.name == null)
                {
                    return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
                }

                var sectionToken = param.TOKEN;

                var baseurl = AppSettings.GetSection("Learning").GetSection("baseUrl").Value;

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                var jsonEnvio = JsonConvert.SerializeObject(User);

                var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");

                contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                string url = "";

                var idUser = GetUsuarioByEmail(user, 0, param).Result;
                if(idUser.Item1)
                {
                    url = baseurl + $"/v1/users/{idUser.Item2.results[0].id}";
                }
                else 
                {
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Não foi possível localizar usuário no Learning pelo email {user.email}.", $"LearningImports_Col{param.CODCOLIGADA}_");
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário não foi atualizado.", $"LearningImports_Col{param.CODCOLIGADA}_");
                    return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
                }

                //##############################################
                HttpResponseMessage resp = client.PatchAsync(url, contentString).Result;
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        retLearning = new ResponseUpdateUserDTO();
                        var _retLearning = JsonConvert.DeserializeObject<ResponseUpdateUserDTO>(jsonRetorno);
                        if (_retLearning != null)
                        {
                            return new Tuple<bool, ResponseUpdateUserDTO>(true, retLearning);
                        }

                        return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());

                    }
                    else
                    {
                        return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
                    }
                }
                else
                {

                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        var ret = JsonConvert.DeserializeObject<responseCreateDTO>(jsonRetorno);
                        _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing LearningJob. " + ret.message, $"LearningImports_Col{param.CODCOLIGADA}_");
                    }

                    return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
                }
            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing LearningJob. " + e.Message, $"LearningImports_Col{param.CODCOLIGADA}_");
                Console.WriteLine("Received an error when executing LearningJob. " + e.Message);
                return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public bool InserirUsuarioMetadados(SkListUserDTO Usuario, UsersRmDTO user, ParamDTO param)
        {
            try
            {
                var querySelect = "select INDINTERNO from ZMDPARAMSOLEXTERNALID where " +
                        $"CODCOLIGADA = '{user.codcoligada}' and ORIGEM = 'LEARNING' and " +
                        $"IDEXTERNO = '{Usuario.results.FirstOrDefault().id}'";


                using (var connection = _context.CreateConnection())
                {
                    var contem = connection.Query(querySelect);

                    if (contem.Count() == 0)
                    {
                        var queryInsert = "insert into ZMDPARAMSOLEXTERNALID " +
                                "(CODCOLIGADA,ORIGEM,IDEXTERNO,INDINTERNO," +
                                "RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON," +
                                "ULTIMAATUDALIZACAO,IMPORTADO) " +
                                "values" +
                                $"('{user.codcoligada}','LEARNING','{Usuario.results.FirstOrDefault().id}','{user.chapa}'," +
                                $"'INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}'," +
                                $"'{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','true')";

                        var result = connection.Execute(queryInsert);

                        if (result != 1)
                        {
                            _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} não atualizado!\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                        }
                    }
                    else
                    {
                        var queryUpdate = $"update ZMDPARAMSOLEXTERNALID set RECMODIFIEDBY = 'INTEGRADOR',RECMODIFIEDON = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                           $"ULTIMAATUDALIZACAO = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' ,IMPORTADO = 'true' " +
                           $"where CODCOLIGADA = '{user.codcoligada}' and ORIGEM = 'LEARNING' and INDINTERNO = '{user.chapa}'";

                        var result = connection.Execute(queryUpdate);

                        if (result != 1)
                        {
                            _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} não atualizado!\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }

                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} atualizado com sucesso!\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                return true;
            }
            catch (Exception ex)
            {
                if (ex.HResult != -2146232060)
                {
                    _Helper.InsertLog($"{user.codcoligada}", "LEARNING", "Erro ao inserir o usuario no metadados", "AtualizaUsuarioMetadados \n Exception: " + ex.Message, "E");
                }
                return false;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public ResponseDtoWithData<TeamsRmDTO> GetAllTeamsMetadados(int codcoligada)
        {
            var query = $"SELECT * FROM ZMD_ID_TEAMS_LEARNING_RM WHERE CODCOLIGADA = {codcoligada}";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var result = connection.Query<TeamsRmDTO>(query);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDtoWithData<TeamsRmDTO>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao consultar usuários do RM: {ex.Message}\n", $"LearningImports_Col{codcoligada}_");
                return new ResponseDtoWithData<TeamsRmDTO>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

        }

        private SkUserDTO Mapper(UsersRmDTO usersRm, ParamDTO param)
        {
            
            try
            {
                List<int> teamids = new();
                List<int> leadersid = new();
                bool isOk = true;

                var diretoria = GetTeamLearning(param, usersRm.diretoria.ToUpper()).Result;
                if(diretoria.IsOk)
                {
                    teamids.Add(diretoria.Data.FirstOrDefault().items.FirstOrDefault(x => x.name.ToUpper() == usersRm.diretoria.ToUpper()).id);
                }
                else
                {
                    isOk = false;
                }

                var area = GetTeamLearning(param, usersRm.area.ToUpper()).Result;
                if (area.IsOk)
                {
                    teamids.Add(area.Data.FirstOrDefault().items.FirstOrDefault(x => x.name.ToUpper() == usersRm.area.ToUpper()).id);
                }
                else
                {
                    isOk = false;
                }

                var jobtitle = GetTeamLearning(param, usersRm.job_title.ToUpper()).Result;
                if (area.IsOk)
                {
                    teamids.Add(jobtitle.Data.FirstOrDefault().items.FirstOrDefault(x => x.name.ToUpper() == usersRm.job_title.ToUpper()).id);
                }
                else
                {
                    isOk = false;
                }

                if (!string.IsNullOrEmpty(usersRm.tag))
                {
                    var lideranca = GetTeamLearning(param, usersRm.tag.Replace("Ç", "C").ToUpper()).Result;
                    if (lideranca.IsOk)
                    {
                        teamids.Add(lideranca.Data.FirstOrDefault().items.FirstOrDefault().id);
                    }
                    else
                    {
                        isOk = false;
                    }
                }

                var lideres = GetUsuarioByEmail(usersRm,0,param,true).Result;
                if(lideres.Item1)
                {
                    leadersid.Add(lideres.Item2.results.FirstOrDefault(x => x.email.ToLower() == usersRm.email.ToLower()).id);
                }
                
                if (!isOk)
                {
                    return new SkUserDTO();
                }

                var _metadata = new Metadata()
                {
                    qr_company_id = "",
                    qr_contract_id = "",
                    qr_user_id = "",
                    departamento = usersRm.department,
                    data_de_admissao = usersRm.admission_date.ToString("dd/MM/yyyy"),
                    filial = usersRm.diretoria,
                    cargo = usersRm.job_title,
                    cpf = usersRm.cpf,
                    tribo = "",
                    chapter = ""
                };

                var dados = new SkUserDTO()
                {
                    email = usersRm.email,
                    name = usersRm.name,
                    password = (System.Environment.GetEnvironmentVariable("LEARNING_INITIAL_PASSWORD") ?? throw new System.InvalidOperationException("Configure LEARNING_INITIAL_PASSWORD.")), // minimum of 6 characters
                    role = "student", // can be = student, expert or admin
                    language = "pt-BR", // can be = pt-BR, en-US or es-ES
                    username = $"{new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds()}",
                    team_ids = teamids.ToArray(),
                    leader_ids = leadersid.ToArray(),
                    metadata = _metadata
                };

                return dados;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
    }
}
