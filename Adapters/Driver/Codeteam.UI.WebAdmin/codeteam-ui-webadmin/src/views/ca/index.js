import { Box } from '@mui/system'
import React from 'react'
import { Typography } from '@mui/material'

const AccessControl = () => {
    return(
        <Box sx={{ 
            margin: '100' }}>

            <Box>
              <Typography variant="h3" gutterBottom component="div">
                  Controle de Acesso
              </Typography>
            </Box>
            <Box>
              <Typography sx={{ maxWidth: '70%'}} variant="h6" gutterBottom component="div">
                Gestão de usuários de plataformas.
              </Typography>
            </Box>
        </Box>
        )
    
}

export default AccessControl
