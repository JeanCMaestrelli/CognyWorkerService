

using CognyWorkerService.DTOs;
using CognyWorkerService.DTOs.RM;
using CognyWorkerService.Services;
using CognyWorkerServiceService.Context;
using Dapper;

namespace CognyWorkerService.Repository.RM
{
    public class RMRepository
    {
        private readonly DapperContext _context;
        private readonly Helper _Helper;
        public RMRepository(DapperContext context, Helper Helper)
        {
            _context = context;
            _Helper = Helper;
        }

        public async Task<ResponseDtoWithData<UsersRmDTO>> GetUsersRm(ParamDTO param)
        {
            var query = $"SELECT * FROM ZMDVW_INTEG_QULTURE_LEARNING WHERE CODCOLIGADA = {param.CODCOLIGADA} and ACTIVE = 'true'";

            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var result = await connection.QueryAsync<UsersRmDTO>(query);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDtoWithData<UsersRmDTO>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao consultar usuários do RM: {ex.Message}\n", "QultureImports");
                return new ResponseDtoWithData<UsersRmDTO>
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
        private string Query(ParamDTO param)
        {
            var query = @"SELECT CODCOLIGADA,
       CHAPA,
       NAME,
       ACTIVE,
       EMAIL,
       TAG,
       SUPERVISOR_EMAIL,
       SUPERVISOR_CPF,
	   CODAREA,
       AREA,
       LOCATION,
       LEVEL,
       RG,
       CPF,
       COUNTRY,
       EDUCATION,
       DEPARTMENT,
       JOB_TITLE,
       NICKNAME,
       SEX,
       GENDER,
       REMOVE_SUPERVISOR,
       TERMINATION_REASON,
       TERMINATION_CAUSE,
       BIRTH_DATE,
       TERMINATION_DATE,
       ADMISSION_DATE,
       LAST_CAREER_MOVE_DATE,
       TIPOPESSOA,
       DATAALTERACAO,
       CCUSTO,
       DIRETORIA

  FROM (SELECT PFUNC.CODCOLIGADA,
               PFUNC.CHAPA AS CHAPA,
               PFUNC.NOME AS NAME,
               CASE
                 WHEN PFUNC.CODSITUACAO = 'D' THEN
                  'false'
                 ELSE
                  'true'
               END AS ACTIVE,
               LOWER(ISNULL(PFCOMPL.EMAILCORP, PPESSOA.EMAIL)) AS EMAIL,
               CASE WHEN PCARGO.CODIGO IN ('C001','C002','C003','C004','C005','C006') THEN 'LIDERANÇA' ELSE NULL END AS TAG,
               GESTOR.EMAILCORP AS SUPERVISOR_EMAIL,
               GESTOR.CPF AS SUPERVISOR_CPF,
			   PSECAO.CODIGO AS CODAREA,
               PSECAO.DESCRICAO AS AREA,
               NULL AS LOCATION,
               NULL AS LEVEL,
               PPESSOA.CARTIDENTIDADE AS RG,
               PPESSOA.CPF AS CPF,
               PPESSOA.PAIS AS COUNTRY,
               PCODINSTRUCAO.DESCRICAO AS EDUCATION,
               PSECAO.DESCRICAO AS DEPARTMENT,
               PFUNCAO.NOME AS JOB_TITLE,
               PPESSOA.APELIDO AS NICKNAME,
               CASE
                 WHEN PPESSOA.SEXO = 'M' THEN
                  'male'
                 WHEN PPESSOA.SEXO = 'F' THEN
                  'female'
               END AS SEX,
               CASE
                 WHEN PPESSOA.SEXO = 'M' THEN
                  'cis_man'
                 WHEN PPESSOA.SEXO = 'F' THEN
                  'cis_woman'
               END AS GENDER,
               'false' AS REMOVE_SUPERVISOR,
               CASE
                 WHEN PFUNC.DATADEMISSAO IS NOT NULL AND
                      PFUNC.TIPODEMISSAO IN ('1', '2', '5', '6', '8') THEN
                  'involuntary'
                 WHEN PFUNC.DATADEMISSAO IS NOT NULL AND
                      PFUNC.TIPODEMISSAO IN ('3', '4', 'V') THEN
                  'voluntary'
                 ELSE
                  NULL
               END AS TERMINATION_REASON,
               CASE
                 WHEN PFUNC.DATADEMISSAO IS NOT NULL AND
                      PFUNC.TIPODEMISSAO IN ('1', '2', '5', '6', '8') AND
                      PFUNC.MOTIVODEMISSAO IN ('02') THEN
                  'staff_reduction'
                 WHEN PFUNC.DATADEMISSAO IS NOT NULL AND
                      PFUNC.TIPODEMISSAO IN ('3', '4', 'V') AND
                      PFUNC.MOTIVODEMISSAO IN ('01') THEN
                  'personal_motives'
                 ELSE
                  NULL
               END AS TERMINATION_CAUSE,
               PPESSOA.DTNASCIMENTO AS BIRTH_DATE,
               PFUNC.DATADEMISSAO AS TERMINATION_DATE,
               PFUNC.DATAADMISSAO AS ADMISSION_DATE,
               SYSDATETIME() AS LAST_CAREER_MOVE_DATE,
               'CLT' AS TIPOPESSOA,
               PFUNC.RECMODIFIEDON AS DATAALTERACAO,
               PCCUSTO.NOME AS 'CCUSTO',
               DIRETORIA.DESCRICAO AS 'DIRETORIA'
          FROM PFUNC
         INNER JOIN PPESSOA
            ON PPESSOA.CODIGO = PFUNC.CODPESSOA
          LEFT JOIN PSECAO
            ON PSECAO.CODCOLIGADA = PFUNC.CODCOLIGADA
           AND PSECAO.CODIGO = PFUNC.CODSECAO
          LEFT JOIN PFRATEIOFIXO
            ON PFRATEIOFIXO.CODCOLIGADA = PFUNC.CODCOLIGADA
           AND PFRATEIOFIXO.CHAPA = PFUNC.CHAPA
          LEFT JOIN PCCUSTO
            ON PCCUSTO.CODCOLIGADA = PFRATEIOFIXO.CODCOLIGADA
           AND PCCUSTO.CODCCUSTO = PFRATEIOFIXO.CODCCUSTO
         INNER JOIN PFCOMPL
            ON PFCOMPL.CODCOLIGADA = PFUNC.CODCOLIGADA
           AND PFCOMPL.CHAPA = PFUNC.CHAPA
          LEFT JOIN PFUNCAO
            ON PFUNCAO.CODCOLIGADA = PFUNC.CODCOLIGADA
           AND PFUNCAO.CODIGO = PFUNC.CODFUNCAO
		  LEFT JOIN PCARGO
			ON PCARGO.CODCOLIGADA = PFUNCAO.CODCOLIGADA
		   AND PCARGO.CODIGO = PFUNCAO.CARGO
          LEFT JOIN PCODESTCIVIL
            ON PCODESTCIVIL.CODINTERNO = PPESSOA.ESTADOCIVIL
          LEFT JOIN PCODSEXO
            ON PCODSEXO.CODINTERNO = PPESSOA.SEXO
          LEFT JOIN PCODNACAO
            ON PCODNACAO.CODINTERNO = PPESSOA.NACIONALIDADE
          LEFT JOIN PCODINSTRUCAO
            ON PCODINSTRUCAO.CODINTERNO = PPESSOA.GRAUINSTRUCAO
          LEFT JOIN GCONSIST DIRETORIA
            ON DIRETORIA.CODTABELA = 'DIRETORIAS'
           AND DIRETORIA.CODCLIENTE = PFCOMPL.DIRETORIA
         OUTER APPLY (SELECT MAX(NOME) NOME
                       FROM PFDEPEND
                      WHERE PFDEPEND.CODCOLIGADA = PFUNC.CODCOLIGADA
                        AND PFDEPEND.CHAPA = PFUNC.CHAPA
                        AND PFDEPEND.GRAUPARENTESCO = '6') PAI
         OUTER APPLY (SELECT MAX(NOME) NOME
                       FROM PFDEPEND
                      WHERE PFDEPEND.CODCOLIGADA = PFUNC.CODCOLIGADA
                        AND PFDEPEND.CHAPA = PFUNC.CHAPA
                        AND PFDEPEND.GRAUPARENTESCO = '7') MAE
         OUTER APPLY (SELECT SUM(VALOR) AS VALOR
                       FROM (SELECT SUM(PFFINANC.VALOR) AS VALOR
                               FROM PFFINANC
                              INNER JOIN PEVENTO
                                 ON PEVENTO.CODCOLIGADA =
                                    PFFINANC.CODCOLIGADA
                                AND PEVENTO.CODIGO = PFFINANC.CODEVENTO
                              WHERE PFFINANC.CODCOLIGADA = PFUNC.CODCOLIGADA
                                AND PFFINANC.CHAPA = PFUNC.CHAPA
                                AND PEVENTO.CODIGOCALCULO = 150
                                AND PEVENTO.PROVDESCBASE = 'D'
                             UNION ALL
                             SELECT SUM(PFFINANC.VALOR) VALOR
                               FROM PFFINANCCOMPL PFFINANC
                              INNER JOIN PEVENTO
                                 ON PEVENTO.CODCOLIGADA =
                                    PFFINANC.CODCOLIGADA
                                AND PEVENTO.CODIGO = PFFINANC.CODEVENTO
                              WHERE PFFINANC.CODCOLIGADA = PFUNC.CODCOLIGADA
                                AND PFFINANC.CHAPA = PFUNC.CHAPA
                                AND PEVENTO.CODIGOCALCULO = 150
                                AND PEVENTO.PROVDESCBASE = 'D') X) RESCISAO
         OUTER APPLY (SELECT GBANCO.NOME
                       FROM GBANCO
                      WHERE GBANCO.NUMBANCO = PFUNC.CODBANCOPAGTO) BANCO
          LEFT JOIN (SELECT 'F' +
                           REPLICATE('0',
                                     2 -
                                     LEN(CONVERT(VARCHAR, PFUNC.CODCOLIGADA))) +
                           RTRIM(CONVERT(VARCHAR, PFUNC.CODCOLIGADA)) +
                           CONVERT(VARCHAR, PFUNC.CHAPA) AS ID,
                           PFUNC.NOME,
                           PFCOMPL.EMAILCORP,
                           PPESSOA.CPF
                      FROM PFUNC
                     INNER JOIN PPESSOA
                        ON PPESSOA.CODIGO = PFUNC.CODPESSOA
                     INNER JOIN PFCOMPL
                        ON PFCOMPL.CODCOLIGADA = PFUNC.CODCOLIGADA
                       AND PFCOMPL.CHAPA = PFUNC.CHAPA
                    UNION ALL
                    SELECT ID,
                           ZMDPRESTADORES.NOMEPESSOA,
                           ZMDPRESTADORES.EMAILCORP,
                           REPLACE(REPLACE(ZMDPRESTADORES.CPF, '.', ''),
                                   '-',
                                   '') AS CPF
                      FROM ZMDPRESTADORES) AS GESTOR
            ON GESTOR.ID = PFCOMPL.GESTOR
         WHERE PFUNC.CODTIPO != 'A'
           AND (PFUNC.DATADEMISSAO >= '2024-11-01' OR
               PFUNC.DATADEMISSAO IS NULL)
        UNION ALL
        SELECT ZMDPRESTADORES.CODCOLIGADA,
               ZMDPRESTADORES.ID AS CHAPA,
               ZMDPRESTADORES.NOMEPESSOA AS NAME,
               CASE
                 WHEN ZMDPRESTADORES.SITUACAO = 'D' THEN
                  'false'
                 ELSE
                  'true'
               END AS ACTIVE,
               LOWER(ISNULL(ZMDPRESTADORES.EMAILCORP,
                            ZMDPRESTADORES.EMAILPESSOAL)) AS EMAIL,
               CASE WHEN PCARGO.CODIGO IN ('C001','C002','C003','C004','C005','C006') THEN 'LIDERANÇA' ELSE NULL END AS TAG,
               GESTOR.EMAILCORP AS SUPERVISOR_EMAIL,
               GESTOR.CPF AS SUPERVISOR_CPF,
			   PSECAO.CODIGO AS CODAREA,
               PSECAO.DESCRICAO AS AREA,
               NULL AS LOCATION,
               NULL AS LEVEL,
               ZMDPRESTADORES.CARTIDENTIDADE AS RG,
               ZMDPRESTADORES.CPF AS CPF,
               GPAIS.DESCRICAO AS COUNTRY,
               PCODINSTRUCAO.DESCRICAO AS EDUCATION,
               PSECAO.DESCRICAO AS DEPARTMENT,
               PFUNCAO.NOME AS JOB_TITLE,
               ZMDPRESTADORES.NOMEPESSOA AS NICKNAME,
               CASE
                 WHEN ZMDPRESTADORES.SEXO = 'M' THEN
                  'male'
                 WHEN ZMDPRESTADORES.SEXO = 'F' THEN
                  'female'
               END AS SEX,
               CASE
                 WHEN ZMDPRESTADORES.SEXO = 'M' THEN
                  'cis_man'
                 WHEN ZMDPRESTADORES.SEXO = 'F' THEN
                  'cis_woman'
               END AS GENDER,
               'false' AS REMOVE_SUPERVISOR,
               CASE
                 WHEN ZMDPRESTADORES.DATADEMISSAO IS NOT NULL AND
                      ZMDPRESTADORES.TIPODEMISSAO IN
                      ('1', '2', '5', '6', '8') THEN
                  'involuntary'
                 WHEN ZMDPRESTADORES.DATADEMISSAO IS NOT NULL AND
                      ZMDPRESTADORES.TIPODEMISSAO IN ('3', '4', 'V') THEN
                  'voluntary'
                 ELSE
                  NULL
               END AS TERMINATION_REASON,
               CASE
                 WHEN ZMDPRESTADORES.DATADEMISSAO IS NOT NULL AND
                      ZMDPRESTADORES.TIPODEMISSAO IN
                      ('1', '2', '5', '6', '8') AND
                      ZMDPRESTADORES.MOTIVODEMISSAO IN ('02') THEN
                  'staff_reduction'
                 WHEN ZMDPRESTADORES.DATADEMISSAO IS NOT NULL AND
                      ZMDPRESTADORES.TIPODEMISSAO IN ('3', '4', 'V') AND
                      ZMDPRESTADORES.MOTIVODEMISSAO IN ('01') THEN
                  'personal_motives'
                 ELSE
                  NULL
               END AS TERMINATION_CAUSE,
               ZMDPRESTADORES.DATANASCIMENTO AS BIRTH_DATE,
               ZMDPRESTADORES.DATADEMISSAO AS TERMINATION_DATE,
               ZMDPRESTADORES.DATAADMISSAO AS ADMISSION_DATE,
               SYSDATETIME() AS LAST_CAREER_MOVE_DATE,
               'PJ' AS TIPOPESSOA,
               ZMDPRESTADORES.RECMODIFIEDON AS DATAALTERACAO,
               PCCUSTO.NOME AS 'CCUSTO',
               DIRETORIA.DESCRICAO AS 'DIRETORIA'
          FROM ZMDPRESTADORES
          LEFT JOIN PSECAO
            ON PSECAO.CODCOLIGADA = ZMDPRESTADORES.CODCOLIGADA
           AND PSECAO.CODIGO = ZMDPRESTADORES.CODSECAO
          LEFT JOIN PCCUSTO
            ON PCCUSTO.CODCOLIGADA = ZMDPRESTADORES.CODCOLIGADA
           AND PCCUSTO.CODCCUSTO = ZMDPRESTADORES.CODCCUSTO
          LEFT JOIN PFUNCAO
            ON PFUNCAO.CODCOLIGADA = ZMDPRESTADORES.CODCOLIGADA
           AND PFUNCAO.CODIGO = ZMDPRESTADORES.CODFUNCAO
		  LEFT JOIN PCARGO
			ON PCARGO.CODCOLIGADA = PFUNCAO.CODCOLIGADA
		   AND PCARGO.CODIGO = PFUNCAO.CARGO
          LEFT JOIN PCODSEXO
            ON PCODSEXO.CODINTERNO = ZMDPRESTADORES.SEXO
          LEFT JOIN PCODINSTRUCAO
            ON PCODINSTRUCAO.CODINTERNO = ZMDPRESTADORES.ESCOLARIDADE
          LEFT JOIN GCONSIST DIRETORIA
            ON DIRETORIA.CODTABELA = 'DIRETORIAS'
           AND DIRETORIA.CODCLIENTE = ZMDPRESTADORES.DIRETORIA
          LEFT JOIN GPAIS
            ON GPAIS.IDPAIS = ZMDPRESTADORES.PAIS
          LEFT JOIN (SELECT 'F' +
                           REPLICATE('0',
                                     2 -
                                     LEN(CONVERT(VARCHAR, PFUNC.CODCOLIGADA))) +
                           RTRIM(CONVERT(VARCHAR, PFUNC.CODCOLIGADA)) +
                           CONVERT(VARCHAR, PFUNC.CHAPA) AS ID,
                           PFUNC.NOME,
                           PFCOMPL.EMAILCORP,
                           PPESSOA.CPF
                      FROM PFUNC
                     INNER JOIN PPESSOA
                        ON PPESSOA.CODIGO = PFUNC.CODPESSOA
                     INNER JOIN PFCOMPL
                        ON PFCOMPL.CODCOLIGADA = PFUNC.CODCOLIGADA
                       AND PFCOMPL.CHAPA = PFUNC.CHAPA
                    UNION ALL
                    SELECT ID,
                           ZMDPRESTADORES.NOMEPESSOA,
                           ZMDPRESTADORES.EMAILCORP,
                           REPLACE(REPLACE(ZMDPRESTADORES.CPF, '.', ''),
                                   '-',
                                   '') AS CPF
                      FROM ZMDPRESTADORES) AS GESTOR
            ON GESTOR.ID = ZMDPRESTADORES.GESTOR
         WHERE (ZMDPRESTADORES.DATADEMISSAO >= '2024-11-01' OR
               ZMDPRESTADORES.DATADEMISSAO IS NULL)
            AND ZMDPRESTADORES.SITUACAO != 'E'
        
        ) AS X " +
 $"where x.CODCOLIGADA = {param.CODCOLIGADA}";
            
            return query;
        }
    }
}
