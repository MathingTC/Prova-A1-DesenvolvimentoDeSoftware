import axios from "axios";
import { useEffect, useState } from "react";
import { Chamado } from "../models/Chamado";
import { Link } from "react-router-dom";

function CadastroChamados(){
    const [chamados, setChamados] = useState<Chamado[]>([])

    useEffect(() => {
        listarChamadosAPI();
    }, [])

    async function listarChamadosAPI() {
         try {
            const resposta = await axios.get<Chamado[]>("http://localhost:5000/api/chamado/listar");
            setChamados(resposta.data);
        } catch (error) {
            console.log(error);
        }
    }
 
    
    return (
        <div>
            <h1>Listar Chamados</h1>
            <table>
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Id</th>
                        <th>Descrição</th>
                        <th>Criado Em</th>
                    </tr>
                </thead>
                <tbody>
                    {chamados.map((chamado) => (
                        <tr key={chamado.id}>
                            <td>{chamado.id}</td>
                            <td>{chamado.descricao}</td>
                            <td>{chamado.status}</td>
                            <td>{chamado.criadoEm}</td>
                            <td>
                                <Link to={`/chamado/alterar/${chamado.id}`}>Alterar</Link>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>

    );
}

export default cadastroChamados;