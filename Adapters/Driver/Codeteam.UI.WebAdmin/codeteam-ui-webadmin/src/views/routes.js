import * as React from 'react'
import Home from '../views/home'
import { Routes, Route } from "react-router-dom"
import Sample from '../views/sample'
import TableBase from '../components/TableBase'
import NotFound404 from '../views/404'
import Unauthorized401 from '../views/401'
import Help from '../views/help'
import AccessControl from '../views/ca'



var components = {
    HOME: Home
    ,PLATFORM: Sample
    ,TENANT: TableBase
    ,404: NotFound404
    ,401: Unauthorized401
    ,HELP: Help
    ,CA: AccessControl
  }

const getRoutes = (routes) =>{
    console.log('routes: ')
    console.log(routes)
    if(!routes) return ( <Routes><Route path="*" exact={true} element={<NotFound404/>} /> </Routes>)
    return (
     <Routes>
      {routes.map(
           (route,index) => {
             var Page = components[route.element] || components['401']
             console.log("Definindo rotas: " + route.path + " element: " + route.element)
             return(<Route key={index} path={route.path} element={<Page/>}/>)
          }
        )}
      {/* <Route path="*" exact={true} element={<NotFound404/>} />  */}
    </Routes>)
  }

export default getRoutes