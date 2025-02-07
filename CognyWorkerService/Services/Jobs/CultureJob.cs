

using CognyWorkerService.DTOs.RM;
using CognyWorkerService.Repository.Culture;
using CognyWorkerService.Repository.RM;
using CognyWorkerServiceService.Context;
using Dapper;

namespace CognyWorkerService.Services.Jobs
{
    class CultureJob
    {
        private readonly DapperContext _context;
        private readonly CultureRepository QultureApi;
        private readonly RMRepository RMRepository;
        private readonly Helper Helper;
        int _Coligada = 0;
        public CultureJob(CultureRepository cultureRepository, RMRepository rMRepository,DapperContext context,
            Helper helper) 
        {
            _context = context;
            QultureApi = cultureRepository;
            RMRepository = rMRepository;
            Helper = helper;
        }

        public void Execute()
        {
            int x = 0;
            try
            {
                Console.WriteLine($"Running QultureJob at {DateTime.Now.ToString()}");

                Helper.LogIntegracaoCtrlLog($" Running QultureJob at {DateTime.Now.ToString()}\n", $"RunningQultureJob_");

                // ########## PARÂMETROS DE INTEGRAÇÃO ###########
                var query = "select * from zmdparamsolides where not tokenqulture is null";
                
                var connection = _context.CreateConnection();
                var result =  connection.Query<ParamDTO>(query);
                connection.Close();
                // ###############################################

                if (result == null || result.Count() == 0)
                {
                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao consultar os parâmetros de integração.\n\n" +
                        $"Query: {query}", $"Error_QultureImports");
                }

                foreach (var param in result)
                {
                    _Coligada = param.CODCOLIGADA;

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ############## Importação Qulture ##############\n", $"QultureImports_Col{param.CODCOLIGADA}_");

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Buscando Usuários do RM coligada {param.CODCOLIGADA}\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                    var users = RMRepository.GetUsersRm(param).Result;
                    if (users.IsOk)
                    {
                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" OK, Resultado: {users.Data.Count} Usuários.\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                        x = 0;
                        foreach (var user in users.Data)
                        {
                            user.cpf = user.cpf.Replace(".","").Replace("-","").Replace("/","");

                            x++;

                            // if (x == 472)
                            // {
                            //     Console.WriteLine("erro");
                            // }
                            //user.name != "NATHALY CRISTINE COMIM" &&
                            //user.name != "JHONATAN DIEGO BOCHI DA SILVA" &&
                            //user.name != "DAVID WILLIAN MORAES" &&
                            //user.name != "PHILIPE LEAL REBELO" &&
                            //user.name != "SAVIO JORDI PIRES SANTOS" &&
                            //user.name != "STHELA RAMONE SILVA DE ASSIS" &&
                            //user.name != "DEIVID HENRIQUE LUJAN"

                            if (user.name != "DEIVID HENRIQUE LUJAN")
                            {
                                var a = user.name;
                                continue;
                            }

                            Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Consultando usuário no Metadados.", $"QultureImports_Col{param.CODCOLIGADA}_");
                            Helper.LogIntegracaoCtrl($"CPF: {user.cpf} \nNome: {user.name} \nDep: {user.department}", $"QultureImports_Col{param.CODCOLIGADA}_");

                            //consulta usuario no metadados
                            var usuario = Helper.ConsultarUsuarioImportado(user, "QULTURE");

                            if (usuario.ExisteNoMetaDados) 
                            {
                                //sim, usuario existe

                                if (usuario.Postar)
                                {
                                    //sim, data de alteração query thiago é maior que a data alteração metadados
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Atualizando Cadastro na Qulture.", $"QultureImports_Col{param.CODCOLIGADA}_");

                                    //resultado do postar é o json da fila de importaçao e nao do usuario importado
                                    var res = QultureApi.Postar(user, usuario.Postar, param);

                                    //consultar o id do usuario na qulture
                                    var resultCPF = QultureApi.GetUsuarioByCPF(user, x, param).Result;
                                    if (resultCPF.Item1)
                                    {
                                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" ****** Sincronizando com o metadados *******", $"QultureImports_Col{param.CODCOLIGADA}_");
                                        QultureApi.AtualizarUsuarioMetadados(resultCPF.Item2,user, param);
                                    }
                                }
                                else
                                {
                                    // nao postar, nao atendeu a condição de data alteração usuario maior que metadados na query thiago 
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" OK, Usuário com cadastro sincronizado.\n\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                                }
                            }
                            else 
                            {
                                //usuario não existe no metadados

                                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Não, usuário não existe no Metadados.", $"QultureImports_Col{param.CODCOLIGADA}_");
                                var res = QultureApi.Postar(user, usuario.Postar, param);

                                var resultCPF = QultureApi.GetUsuarioByCPF(user, x, param).Result;
                                if (resultCPF.Item1)
                                {
                                    //Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" ****** Cadastro Criado/Importado por outros meios *******", $"QultureImports_Col{param.CODCOLIGADA}_");
                                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" ****** Sincronizando com o metadados *******", $"QultureImports_Col{param.CODCOLIGADA}_");
                                    QultureApi.InserirUsuarioMetadados(resultCPF.Item2, user, param);
                                }
                            }

                            /*if (postar.ExisteRM)
                             {
                                  para entrar aqui para postar, o usuário foi alterado ou é novo.
                                 if (user.active == false)
                                 {
                                     Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário inativo buscando o próximo registro.", $"QultureImports_Col{param.CODCOLIGADA}_");
                                     continue;
                                 }
                                 else if (postar.Item2)
                                 if (postar.Postar)
                                 {
                                     Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Sim, usuário importado previamente via este integrador, Data: {user.dataalteracao.ToString("dd/MM/yy HH:mm")}.", $"QultureImports_Col{param.CODCOLIGADA}_");
                                     Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Atualizando Cadastro na Qulture.", $"QultureImports_Col{param.CODCOLIGADA}_");
                                 }
                                 else
                                 {
                                     Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Não, usuário não importado previamente via este integrador.", $"QultureImports_Col{param.CODCOLIGADA}_");
                                     Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Verificando se cadastro foi importado por outros meios.", $"QultureImports_Col{param.CODCOLIGADA}_");

                                     //verifica se existe na qulture
                                     var resultCPF = QultureApi.GetUsuarioByCPF(user, x, param).Result;
                                     if (resultCPF.Item1)
                                     {
                                         //Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" ****** Cadastro Criado/Importado por outros meios *******", $"QultureImports_Col{param.CODCOLIGADA}_");
                                         Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" ****** Sincronizando com o metadados *******", $"QultureImports_Col{param.CODCOLIGADA}_");
                                         QultureApi.AtualizaUsuarioMetadados(resultCPF.Item2, user, param);
                                     }
                                     Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Não, Criando Cadastro na Qulture via este integrador.", $"QultureImports_Col{param.CODCOLIGADA}_");
                                 }

                                 var res = QultureApi.Postar(user, postar.Item2, param);

                             }
                             else
                             {
                                 if (postar.Item2)
                                     Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" OK, Usuário com cadastro sincronizado.\n\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                             }*/

                        }

                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Integração coligada {param.CODCOLIGADA} finalizada, integrados: {x}\n", $"QultureImports_Col{param.CODCOLIGADA}_");
                    }

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"QultureImports_Col{_Coligada}_");

                }

                connection.Dispose();

            }
            catch (Exception e)
            {
                // if (x == 0)
                // {
                //     Console.WriteLine("erro");
                // }
                Helper.LogIntegracaoCtrlLog($" {DateTime.Now.ToString()} Error on execution {e.Message} \n", $"RunningQultureJob_");
                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing CultureJob. " + e.Message, $"QultureImports_Col{_Coligada}_");
                Console.WriteLine("Received an error when executing CultureJob. " + e.Message);
                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"QultureImports_Col{_Coligada}_");
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

    }
}
