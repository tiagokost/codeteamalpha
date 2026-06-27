import * as React from 'react'
import './App.css'
import themeDefault from './../theme'
import Box from '@mui/material/Box'
import { ThemeProvider } from '@mui/material/styles'
import Template from './Template'
import Footer from '../components/Footer'
import BreadcrumbsCustom from '../components/Breadcrumbs'
import getRoutes from './routes'
import getUserResourceMenu, { getRoutesAuthFromUser } from '../secure/SecureResource'
import { getCookie } from '../data/Cache'


class App extends React.Component {

  constructor(){  
    super() 

    this.state = {
      open: getCookie('menu-open')==='true'?true:false
      ,routesAuth: []
      ,menu:[]
    }
  }

  componentDidMount(){
    
    getUserResourceMenu()
      .then(resource=>this.setState({menu:resource}))
      .then(resource=>{console.log(resource)})
    
    getRoutesAuthFromUser()
      .then(routes => this.setState({routesAuth:routes}))
  }

  render(){
    const {menu,open,routesAuth} = this.state
    const setOpen = (value) => {
      this.setState({open:value})     
    }
    return (
      <ThemeProvider theme={themeDefault}>
  
          <Template
            menu={menu}
            open={open}
            setOpen={setOpen}
            systemName1="CODE"
            systemName2="TEAM"
            env={'homolog'}
          >
            <BreadcrumbsCustom/>
            <Box sx={{ 
  
                  display: 'fex'
                  , flexWrap:'wrap'
                  , alignContent: 'space-between'
                  , minHeight: window.innerHeight - 110
                  
                }}>
                   {/* {console.log("AppClass.routesAuth: ")}
                   {console.log(routesAuth)} */}
                   {getRoutes(routesAuth)}
  
                  <Footer/>
            </Box>
            
          </Template>      
      
      </ThemeProvider>
  
    )
  }
}


export default App


