import { Box } from '@mui/system'
import React from 'react'
import { Typography } from '@mui/material'

const Unauthorized401 = () => {
    return(
        <Box sx={{ 
            margin: '100' }}>

            <Box>
              <Typography variant="h3" gutterBottom component="div">
                  401 Unauthorized
              </Typography>
            </Box>
            <Box>
              <Typography sx={{ maxWidth: '70%'}} variant="h6" gutterBottom component="div">
              O código de resposta de status de erro do cliente HTTP 401 Unauthorized  indica que a solicitação não foi aplicada porque não possui credenciais de autenticação válidas para o recurso de destino.
              
               </Typography>
            </Box>
        </Box>
        )
    
}

export default Unauthorized401
