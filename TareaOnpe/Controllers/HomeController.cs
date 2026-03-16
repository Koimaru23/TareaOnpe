using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TareaOnpe.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace TareaOnpe.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Participacion_Total(string id, string departamento, string provincia, string distrito)
        {
            var participacionList = new List<ParticipacionModel>();
            string constr = _configuration.GetConnectionString("OnpeDB");
            string ambito = string.IsNullOrEmpty(id) ? "Nacional" : id;
            ViewBag.Ambito = ambito;
            ViewBag.Departamento = departamento;
            ViewBag.Provincia = provincia;
            ViewBag.Distrito = distrito;

            string spName = ambito == "Extranjero" ? "usp_getVotosExtranjero" : "usp_getVotosPeru";
            string paramValue = null;

            if (!string.IsNullOrEmpty(provincia) || !string.IsNullOrEmpty(distrito))
            {
                spName = "usp_getVotosProvincia";
                paramValue = provincia;
            }
            else if (!string.IsNullOrEmpty(departamento))
            {
                spName = "usp_getVotosDepartamento";
                paramValue = departamento;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand($"EXEC {spName}{(string.IsNullOrEmpty(paramValue) ? "" : " @id")}", con))
                    {
                        if (!string.IsNullOrEmpty(paramValue))
                        {
                            cmd.Parameters.AddWithValue("@id", paramValue);
                        }
                        
                        con.Open();
                        using (SqlDataReader sdr = cmd.ExecuteReader())
                        {
                            int idColIndex = -1;
                            for (int i = 0; i < sdr.FieldCount; i++)
                            {
                                if (sdr.GetName(i).Equals("id", StringComparison.OrdinalIgnoreCase))
                                {
                                    idColIndex = i;
                                    break;
                                }
                            }

                            while (sdr.Read())
                            {
                                participacionList.Add(new ParticipacionModel
                                {
                                    id = idColIndex >= 0 ? Convert.ToInt32(sdr[idColIndex]) : 0,
                                    DPD = sdr["DPD"].ToString(),
                                    TV = Convert.ToInt32(sdr["TV"]),
                                    PTV = sdr["PTV"].ToString(),
                                    TA = Convert.ToInt32(sdr["TA"]),
                                    PTA = sdr["PTA"].ToString(),
                                    EH = Convert.ToInt32(sdr["EH"])
                                });
                            }
                        }
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Participacion Total");
            }

            if (!string.IsNullOrEmpty(distrito))
            {
                participacionList = participacionList.Where(x => x.DPD == distrito).ToList();
            }

            return View(participacionList);
        }

        public IActionResult Participacion()
        {
            var participacionList = new List<ParticipacionModel>();
            string constr = _configuration.GetConnectionString("OnpeDB");

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC usp_getVotosPeru", con))
                    {
                        con.Open();
                        using (SqlDataReader sdr = cmd.ExecuteReader())
                        {
                            int idColIndex = -1;
                            for (int i = 0; i < sdr.FieldCount; i++)
                            {
                                if (sdr.GetName(i).Equals("id", StringComparison.OrdinalIgnoreCase))
                                {
                                    idColIndex = i;
                                    break;
                                }
                            }

                            while (sdr.Read())
                            {
                                participacionList.Add(new ParticipacionModel
                                {
                                    id = idColIndex >= 0 ? Convert.ToInt32(sdr[idColIndex]) : 0,
                                    DPD = sdr["DPD"].ToString(),
                                    TV = Convert.ToInt32(sdr["TV"]),
                                    PTV = sdr["PTV"].ToString(),
                                    TA = Convert.ToInt32(sdr["TA"]),
                                    PTA = sdr["PTA"].ToString(),
                                    EH = Convert.ToInt32(sdr["EH"])
                                });
                            }
                        }
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Participacion");
            }

            return View(participacionList);
        }

        public IActionResult Actas_Numero()
        {
            ViewData["ActiveTab"] = "Actas";
            return View();
        }

        [HttpPost]
        public IActionResult Actas_Numero(string nroMesa)
        {
            ViewData["ActiveTab"] = "Actas";
            ActaModel acta = null;

            if (!string.IsNullOrEmpty(nroMesa))
            {
                ViewBag.NroMesa = nroMesa;
                string constr = _configuration.GetConnectionString("OnpeDB");

                try
                {
                    using (SqlConnection con = new SqlConnection(constr))
                    {
                        using (SqlCommand cmd = new SqlCommand("EXEC usp_getGrupoVotacion @id", con))
                        {
                            cmd.Parameters.AddWithValue("@id", nroMesa);
                            con.Open();
                            using (SqlDataReader sdr = cmd.ExecuteReader())
                            {
                                if (sdr.Read())
                                {
                                    acta = new ActaModel
                                    {
                                        Departamento = sdr["Departamento"].ToString(),
                                        Provincia = sdr["Provincia"].ToString(),
                                        Distrito = sdr["Distrito"].ToString(),
                                        RazonSocial = sdr["RazonSocial"].ToString(),
                                        Direccion = sdr["Direccion"].ToString(),
                                        idLocalVotacion = Convert.ToInt32(sdr["idLocalVotacion"]),
                                        idGrupoVotacion = sdr["idGrupoVotacion"].ToString(),
                                        nCopia = sdr["nCopia"].ToString(),
                                        idEstadoActa = Convert.ToInt32(sdr["idEstadoActa"]),
                                        ElectoresHabiles = Convert.ToInt32(sdr["ElectoresHabiles"]),
                                        TotalVotantes = Convert.ToInt32(sdr["TotalVotantes"]),
                                        P1 = Convert.ToInt32(sdr["P1"]),
                                        P2 = Convert.ToInt32(sdr["P2"]),
                                        VotosBlancos = Convert.ToInt32(sdr["VotosBlancos"]),
                                        VotosNulos = Convert.ToInt32(sdr["VotosNulos"]),
                                        VotosImpugnados = Convert.ToInt32(sdr["VotosImpugnados"])
                                    };
                                }
                            }
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching Acta {NroMesa}", nroMesa);
                }

                ViewBag.MesaEncontrada = acta != null;
            }
            return View(acta);
        }

        public IActionResult Actas_Ubigeo()
        {
            ViewData["ActiveTab"] = "Actas";
            return View();
        }

        [HttpGet]
        public JsonResult GetDepartamentos(string ambito = "P")
        {
            var list = new List<DepartamentoModel>();
            string constr = _configuration.GetConnectionString("OnpeDB");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC usp_getDepartamentos", con))
                    {
                        con.Open();
                        using (SqlDataReader sdr = cmd.ExecuteReader())
                        {
                            while (sdr.Read())
                            {
                                list.Add(new DepartamentoModel
                                {
                                    idDepartamento = Convert.ToInt32(sdr["idDepartamento"]),
                                    Detalle = sdr["Detalle"].ToString()?.Trim()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Departamentos");
            }

            if (ambito == "E")
            {
                list = list.Where(x => x.idDepartamento > 25).ToList();
            }
            else
            {
                list = list.Where(x => x.idDepartamento <= 25).ToList();
            }

            return Json(list);
        }

        [HttpGet]
        public JsonResult GetProvincias(int id)
        {
            var list = new List<ProvinciaModel>();
            string constr = _configuration.GetConnectionString("OnpeDB");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC usp_getProvincias @idDepartamento", con))
                    {
                        cmd.Parameters.AddWithValue("@idDepartamento", id);
                        con.Open();
                        using (SqlDataReader sdr = cmd.ExecuteReader())
                        {
                            while (sdr.Read())
                            {
                                list.Add(new ProvinciaModel
                                {
                                    idProvincia = Convert.ToInt32(sdr["idProvincia"]),
                                    Detalle = sdr["Detalle"].ToString()?.Trim()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Provincias for id {Id}", id);
            }
            return Json(list);
        }

        [HttpGet]
        public JsonResult GetDistritos(int id)
        {
            var list = new List<DistritoModel>();
            string constr = _configuration.GetConnectionString("OnpeDB");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC usp_getDistritos @idProvincia", con))
                    {
                        cmd.Parameters.AddWithValue("@idProvincia", id);
                        con.Open();
                        using (SqlDataReader sdr = cmd.ExecuteReader())
                        {
                            while (sdr.Read())
                            {
                                list.Add(new DistritoModel
                                {
                                    idDistrito = Convert.ToInt32(sdr["idDistrito"]),
                                    Detalle = sdr["Detalle"].ToString()?.Trim()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Distritos for id {Id}", id);
            }
            return Json(list);
        }

        [HttpGet]
        public JsonResult GetLocales(int id)
        {
            var list = new List<LocalVotacionModel>();
            string constr = _configuration.GetConnectionString("OnpeDB");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC usp_getLocalesVotacion @idDistrito", con))
                    {
                        cmd.Parameters.AddWithValue("@idDistrito", id);
                        con.Open();
                        using (SqlDataReader sdr = cmd.ExecuteReader())
                        {
                            while (sdr.Read())
                            {
                                list.Add(new LocalVotacionModel
                                {
                                    idLocalVotacion = Convert.ToInt32(sdr["idLocalVotacion"]),
                                    RazonSocial = sdr["RazonSocial"].ToString()?.Trim()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Locales for id {Id}", id);
            }
            return Json(list);
        }

        [HttpGet]
        public JsonResult GetMesas(int id)
        {
            var list = new List<GrupoVotacionModel>();
            string constr = _configuration.GetConnectionString("OnpeDB");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC usp_getGruposVotacion @idLocalVotacion", con))
                    {
                        cmd.Parameters.AddWithValue("@idLocalVotacion", id);
                        con.Open();
                        using (SqlDataReader sdr = cmd.ExecuteReader())
                        {
                            while (sdr.Read())
                            {
                                list.Add(new GrupoVotacionModel
                                {
                                    idGrupoVotacion = sdr["idGrupoVotacion"].ToString()?.Trim()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Mesas for id {Id}", id);
            }
            return Json(list);
        }

        [HttpGet]
        public JsonResult GetActaDetalle(string id)
        {
            ActaModel acta = null;
            string constr = _configuration.GetConnectionString("OnpeDB");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("EXEC usp_getGrupoVotacion @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        con.Open();
                        using (SqlDataReader sdr = cmd.ExecuteReader())
                        {
                            if (sdr.Read())
                            {
                                acta = new ActaModel
                                {
                                    Departamento = sdr["Departamento"].ToString()?.Trim(),
                                    Provincia = sdr["Provincia"].ToString()?.Trim(),
                                    Distrito = sdr["Distrito"].ToString()?.Trim(),
                                    RazonSocial = sdr["RazonSocial"].ToString()?.Trim(),
                                    Direccion = sdr["Direccion"].ToString()?.Trim(),
                                    idLocalVotacion = Convert.ToInt32(sdr["idLocalVotacion"]),
                                    idGrupoVotacion = sdr["idGrupoVotacion"].ToString()?.Trim(),
                                    nCopia = sdr["nCopia"].ToString()?.Trim(),
                                    idEstadoActa = Convert.ToInt32(sdr["idEstadoActa"]),
                                    ElectoresHabiles = Convert.ToInt32(sdr["ElectoresHabiles"]),
                                    TotalVotantes = Convert.ToInt32(sdr["TotalVotantes"]),
                                    P1 = Convert.ToInt32(sdr["P1"]),
                                    P2 = Convert.ToInt32(sdr["P2"]),
                                    VotosBlancos = Convert.ToInt32(sdr["VotosBlancos"]),
                                    VotosNulos = Convert.ToInt32(sdr["VotosNulos"]),
                                    VotosImpugnados = Convert.ToInt32(sdr["VotosImpugnados"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching ActaDetalle for id {Id}", id);
            }
            return Json(acta);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
