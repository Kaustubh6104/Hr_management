import React,{useState,useEffect} from 'react';
import {createRoot} from 'react-dom/client';
import {BrowserRouter,Routes,Route,Link,Navigate} from 'react-router-dom';
import './style.css';
const BASE=import.meta.env.VITE_API_URL || 'http://localhost:5000/api';
function App(){
 const [token,setToken]=useState(sessionStorage.getItem('token')||'');
 const logout=()=>{sessionStorage.removeItem('token');setToken('');};
 async function api(path,method='GET',body){
  const r=await fetch(BASE+path,{method,headers:{'Content-Type':'application/json',...(token?{Authorization:`Bearer ${token}`}:{})},...(body?{body:JSON.stringify(body)}:{})});
  if(r.status===401 && path!='/Auth/login')logout();
  if(!r.ok)throw new Error(await r.text()||`HTTP ${r.status}`);
  return r.status===204?null:r.json();
 }
 return <BrowserRouter>{token?<><header><strong>HR Management</strong><nav><Link to="/employees">Employees</Link><Link to="/departments">Departments</Link><button onClick={logout}>Logout</button></nav></header><Routes><Route path="/employees" element={<Crud key="emp" employee api={api}/>}/><Route path="/departments" element={<Crud key="dept" api={api}/>}/><Route path="*" element={<Navigate to="/employees" replace/>}/></Routes></>:<Login api={api} onLogin={t=>{sessionStorage.setItem('token',t);setToken(t);}}/>}</BrowserRouter>;
}
function Login({api,onLogin}){const [username,U]=useState('');const [password,P]=useState('');const [error,E]=useState('');return <main className="login"><h1>HR Management</h1><p>Sign in to access your workspace.</p><form onSubmit={async e=>{e.preventDefault();try{onLogin((await api('/Auth/login','POST',{username,password})).token);}catch(e){E(e.message);}}}><label>Username<input required value={username} onChange={e=>U(e.target.value)}/></label><label>Password<input required type="password" value={password} onChange={e=>P(e.target.value)}/></label><button>Sign in</button></form>{error&&<p role="alert">{error}</p>}</main>}
function Crud({employee=false,api}){
 const path=employee?'/Employee':'/Department', id=employee?'employeeId':'departmentId';
 const blank=()=>employee?{name:'',salary:'',departmentId:''}:{departmentName:''};
 const [rows,R]=useState([]),[deps,D]=useState([]),[form,F]=useState(blank),[edit,I]=useState(null),[error,E]=useState(''),[search,S]=useState('');
 async function load(){try{R(await api(path));if(employee)D(await api('/Department'));}catch(e){E(e.message);}}
 useEffect(()=>{load();},[]);
 function reset(){I(null);F(blank());}
 function field(k,v){F(old=>({...old,[k]:v}));}
 async function save(e){e.preventDefault();E('');try{const body=employee?{...form,salary:Number(form.salary),departmentId:Number(form.departmentId)}:form;await api(path+(edit===null?'':'/'+edit),edit===null?'POST':'PUT',body);reset();await load();}catch(e){E(e.message);}}
 async function remove(n){if(!confirm('Delete this record?'))return;E('');try{await api(path+'/'+n,'DELETE');if(edit===n)reset();await load();}catch(e){E(e.message);}}
 return <main><h1>{employee?'Employees':'Departments'}</h1><section><h2>{edit===null?'Add':'Edit'} {employee?'employee':'department'}</h2><form onSubmit={save}><label>Name<input required maxLength={100} value={employee?form.name:form.departmentName} onChange={e=>field(employee?'name':'departmentName',e.target.value)}/></label>{employee&&<><label>Salary<input required type="number" min="0" max="9999999999.99" step="0.01" value={form.salary} onChange={e=>field('salary',e.target.value)}/></label><label>Department<select required value={form.departmentId} onChange={e=>field('departmentId',e.target.value)}><option value="">Select department</option>{deps.map(d=><option key={d.departmentId} value={d.departmentId}>{d.departmentName}</option>)}</select></label></>}<div><button>{edit===null?'Create':'Update'}</button> <button type="button" className="secondary" onClick={reset}>Cancel</button></div></form></section>{error&&<p role="alert">{error}</p>}<section><input placeholder="Search by name" value={search} onChange={e=>S(e.target.value)}/><div className="scroll"><table><thead><tr><th>ID</th><th>Name</th>{employee&&<><th>Salary</th><th>Department</th></>}<th>Actions</th></tr></thead><tbody>{rows.filter(r=>(employee?r.name:r.departmentName).toLowerCase().includes(search.toLowerCase())).map(r=><tr key={r[id]}><td>{r[id]}</td><td>{employee?r.name:r.departmentName}</td>{employee&&<><td>{r.salary}</td><td>{deps.find(d=>d.departmentId===r.departmentId)?.departmentName||r.departmentId}</td></>}<td><button onClick={()=>{I(r[id]);F({...r});}}>Edit</button> <button className="danger" onClick={()=>remove(r[id])}>Delete</button></td></tr>)}</tbody></table></div>{!rows.length&&<p>No records yet.</p>}</section></main>;
}
createRoot(document.getElementById('root')).render(<App/>);
