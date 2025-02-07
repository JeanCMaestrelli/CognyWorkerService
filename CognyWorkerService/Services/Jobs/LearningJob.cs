
using CognyWorkerService.DTOs.RM;
using CognyWorkerService.DTOs.Skore;
using CognyWorkerService.Repository.Culture;
using CognyWorkerService.Repository.RM;
using CognyWorkerService.Repository.Skore;
using CognyWorkerServiceService.Context;
using Dapper;

namespace CognyWorkerService.Services.Jobs
{
    public class LearningJob
    {
        private readonly DapperContext _context;
        private readonly LearningRepository LearningApi;
        private readonly RMRepository RMRepository;
        private readonly Helper Helper;
        int _Coligada = 0;
        

        public LearningJob(LearningRepository learningRepository, RMRepository rMRepository, DapperContext context,
            Helper helper)
        {
            _context = context;
            LearningApi = learningRepository;
            RMRepository = rMRepository;
            Helper = helper;
        }

        public void Execute()
        {

            int x = 0;
            SkTokenDTO token = new();
            try
            {
                Console.WriteLine($"Running LearningJob at {DateTime.Now.ToString()}");

                Helper.LogIntegracaoCtrlLog($" Running LearningJob at {DateTime.Now.ToString()}\n", $"RunningLearningJob_");

                // ########## PARÂMETROS DE INTEGRAÇÃO ###########
                var query = "select * from zmdparamslearning where not token is null order by company_id";

                var connection = _context.CreateConnection();
                var result = connection.Query<ParamDTO>(query);
                connection.Close();
                // ###############################################

                if (result == null || result.Count() == 0)
                {
                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao consultar os parâmetros de integração.\n\n" +
                        $"Query: {query}", $"Error_LearningImports");
                }

                foreach (var param in result)
                {
                    _Coligada = param.CODCOLIGADA;

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ############## Importação Learning ##############\n", $"LearningImports_Col{param.CODCOLIGADA}_");

                    /*fazer o get token o param ja tem o company id atribuir o token ao objeto parametro
                    if (param.COMPANY_ID != token.company_id)
                    {
                        token = await LearningApi.GetToken(param);
                        if (token.token == null)
                        {
                            Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"LearningImports_Col{_Coligada}_");
                            continue;
                        }
                    }
                    param.TOKEN = token.token;*/

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Buscando Usuários do RM coligada {param.CODCOLIGADA}\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                    
                    var users = RMRepository.GetUsersRm(param).Result;

                    if (users.IsOk)
                    {
                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" OK, Resultado: {users.Data.Count} Usuários.\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                        
                        x = 0;

                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Verificando Times.\n", $"LearningImports_Col{param.CODCOLIGADA}_");

                        //pega os times do user e verifica se tem o id no metadados, se nao tiver cria
                        bool isOk = LearningApi.VerificarTimes(users.Data, param);

                        if (!isOk)
                        {
                            Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"LearningImports_Col{_Coligada}_");
                            continue;
                        }

                        foreach (var user in users.Data)
                        {

                            user.cpf = user.cpf.Replace(".", "").Replace("-", "").Replace("/", "");

                            x++;

                            Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Consultando usuário no Metadados.", $"LearningImports_Col{param.CODCOLIGADA}_");
                            
                            Helper.LogIntegracaoCtrl($"CPF: {user.cpf} \nNome: {user.name} \nDep: {user.department}", $"LearningImports_Col{param.CODCOLIGADA}_");

                            //consulta usuario no metadados
                            var usuario = Helper.ConsultarUsuarioImportado(user, "LEARNING");

                            if (usuario.ExisteNoMetaDados)
                            {
                                //sim, usuario existe no metadados
                                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário Existente no Metadados.", $"LearningImports_Col{param.CODCOLIGADA}_");

                                //verifica se existe na api do learning
                                var resultCPF = LearningApi.GetUsuarioByEmail(user, x, param).Result;
                                if (resultCPF.Item1)
                                {
                                    //existe no learning entao update user no learning e update no metadados
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário existe no Learning.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                   
                                    //atualizar o usuario no learning se atender a condicao das datas
                                    if (usuario.Postar)
                                    {
                                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Atualizando Usuário no Learning.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                        LearningApi.UpdateUserLearning(user,x, param);

                                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Sincronizando com o metadados.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                        LearningApi.InserirUsuarioMetadados(resultCPF.Item2, user, param);
                                    }
                                    else
                                    {
                                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário com cadastro sincronizado.\n\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    }
                                }
                                else
                                {

                                    //não existe no learning create user e atualiza no metadados
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário Não Existe no Learning.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Criando Usuário no Learning.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    var ret = LearningApi.CreateUserLearning(user, x, param);
                                    if (ret.Item1)
                                    {
                                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Sincronizando com o metadados.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                        LearningApi.InserirUsuarioMetadados(ret.Item2, user, param);
                                    }
                                    else
                                    {
                                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao criar Usúario no Learning ", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    }
                                }
                            }
                            else
                            {
                                //usuario não existe no metadados
                                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário não existe no Metadados.", $"LearningImports_Col{param.CODCOLIGADA}_");

                                //verifica se existe na api do learning
                                var resultCPF = LearningApi.GetUsuarioByEmail(user, x, param).Result;
                                if (resultCPF.Item1)
                                {
                                    //existe entao update user no learning e cria no metadados
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário existe no Learning.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Sincronizando com o metadados.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    LearningApi.InserirUsuarioMetadados(resultCPF.Item2, user, param);
                                }
                                else
                                {
                                    //não existe create user e cria no metadados
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário não existe no Learning.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Criando Usuário no Learning.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    var ret = LearningApi.CreateUserLearning(user,x,param);
                                    if (ret.Item1)
                                    {
                                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Sincronizando com o metadados.", $"LearningImports_Col{param.CODCOLIGADA}_");
                                        LearningApi.InserirUsuarioMetadados(ret.Item2, user, param);
                                    }
                                    else
                                    {
                                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao criar Usúario no Learning.\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                                    } 
                                }
                            }
                        }

                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Integração coligada {param.CODCOLIGADA} finalizada, integrados: {x}\n", $"LearningImports_Col{param.CODCOLIGADA}_");
                    }

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"LearningImports_Col{_Coligada}_");
                    break;
                }

                connection.Dispose();

            }
            catch (Exception e)
            {
                // if (x == 0)
                // {
                //     Console.WriteLine("erro");
                // }
                Helper.LogIntegracaoCtrlLog($" {DateTime.Now.ToString()} Error on execution {e.Message} \n", $"RunningLearningJob_");
                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing CultureJob. " + e.Message, $"LearningImports_Col{_Coligada}_");
                Console.WriteLine("Received an error when executing LearningJob. " + e.Message);
                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"LearningImports_Col{_Coligada}_");
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private bool a()
        {
            Thread.Sleep(1000);
            return true;
        }
    }
}
